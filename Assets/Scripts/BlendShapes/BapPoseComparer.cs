using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// Debug tool: compares the pose of a CC5 character with a classic character that replays the same BAP frames
// (see BlendShapeGretaCharacterAnimator.bapMirror). For every segment calibrated by RestPoseReference
// (joint -> next joint), it measures the angle between the two characters, each in its own root space, so the
// two characters can stand anywhere. Angles (degrees) are written each frame to Logs/bap_compare.csv.
public class BapPoseComparer : MonoBehaviour
{
    public BlendShapeGretaCharacterAnimator cc5;
    public GretaCharacterAnimator reference;

    [Header("Current worst difference per body part (degrees)")]
    public float spineAndHead, arms, hands, thumbs, fingers, legs;

    [Header("Worst difference since start (degrees)")]
    public float maxSpineAndHead, maxArms, maxHands, maxThumbs, maxFingers, maxLegs;
    public string worstSegment;
    public float worstAngle;

    private List<KeyValuePair<string, string>> pairs;
    private StreamWriter csv;

    void Start()
    {
        Init();
    }

    public void Init()
    {
        if (cc5 == null || reference == null) return;
        Dictionary<string, Vector3> joints = RestPoseReference.Load(RestPoseReference.FilePath);
        pairs = new List<KeyValuePair<string, string>>();
        foreach (RestPoseReference.Segment s in RestPoseReference.Segments(cc5.GretaBoneNames, cc5.getBone, joints))
            foreach (string t in s.targets)
                if (reference.getBone(s.bone) != null && reference.getBone(t) != null)
                    pairs.Add(new KeyValuePair<string, string>(s.bone, t));

        Directory.CreateDirectory("Logs");
        if (csv != null) csv.Close();
        csv = new StreamWriter("Logs/bap_compare.csv", false, Encoding.UTF8);
        csv.WriteLine("time;" + string.Join(";", pairs.Select(p => p.Key + ">" + p.Value)));
    }

    void OnDestroy()
    {
        if (csv != null) csv.Close();
    }

    private static Vector3 Dir(Transform root, Transform from, Transform to)
    {
        return root.InverseTransformDirection(to.position - from.position).normalized;
    }

    private static string Part(string bone)
    {
        if (bone.Contains("Thumb")) return "thumbs";
        if (bone.Contains("Hand") && bone != "LeftHand" && bone != "RightHand") return "fingers";
        if (bone.EndsWith("Hand")) return "hands";
        if (bone.Contains("Shoulder") || bone.Contains("Arm")) return "arms";
        if (bone.Contains("Leg") || bone.Contains("Foot")) return "legs";
        return "spineAndHead";
    }

    void LateUpdate()
    {
        if (cc5 == null || reference == null || pairs == null) return;
        Dictionary<string, float> worst = new Dictionary<string, float>
            { { "spineAndHead", 0 }, { "arms", 0 }, { "hands", 0 }, { "thumbs", 0 }, { "fingers", 0 }, { "legs", 0 } };
        StringBuilder line = new StringBuilder(Time.time.ToString("F2", System.Globalization.CultureInfo.InvariantCulture));
        foreach (KeyValuePair<string, string> p in pairs)
        {
            float d = Vector3.Angle(Dir(cc5.transform, cc5.getBone(p.Key), cc5.getBone(p.Value)),
                                    Dir(reference.transform, reference.getBone(p.Key), reference.getBone(p.Value)));
            string part = Part(p.Key);
            worst[part] = Mathf.Max(worst[part], d);
            if (d > worstAngle) { worstAngle = d; worstSegment = p.Key + " > " + p.Value; }
            line.Append(';').Append(d.ToString("F1", System.Globalization.CultureInfo.InvariantCulture));
        }
        spineAndHead = worst["spineAndHead"]; arms = worst["arms"]; hands = worst["hands"];
        thumbs = worst["thumbs"]; fingers = worst["fingers"]; legs = worst["legs"];
        maxSpineAndHead = Mathf.Max(maxSpineAndHead, spineAndHead); maxArms = Mathf.Max(maxArms, arms);
        maxHands = Mathf.Max(maxHands, hands); maxThumbs = Mathf.Max(maxThumbs, thumbs);
        maxFingers = Mathf.Max(maxFingers, fingers); maxLegs = Mathf.Max(maxLegs, legs);
        if (csv != null) csv.WriteLine(line.ToString());
    }
}
