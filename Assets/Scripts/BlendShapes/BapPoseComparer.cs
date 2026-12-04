using System.IO;
using System.Text;
using UnityEngine;

// Debug tool: compares the arm and hand pose of a CC5 character with a classic character that replays
// the same BAP frames (see BlendShapeGretaCharacterAnimator.bapMirror). Every direction is expressed in
// each character's own root space, so the two characters can stand anywhere in the scene.
// Angles (degrees) are written each frame to Logs/bap_compare.csv.
public class BapPoseComparer : MonoBehaviour
{
    public BlendShapeGretaCharacterAnimator cc5;
    public GretaCharacterAnimator reference;

    [Header("Current difference (degrees)")]
    public float leftUpperArm, leftForeArm, leftHand, leftPalm, leftThumb;
    public float rightUpperArm, rightForeArm, rightHand, rightPalm, rightThumb;

    [Header("Maximum since start (degrees)")]
    public float maxUpperArm, maxForeArm, maxHand, maxPalm, maxThumb;

    private StreamWriter csv;

    void Start()
    {
        Directory.CreateDirectory("Logs");
        csv = new StreamWriter("Logs/bap_compare.csv", false, Encoding.UTF8);
        csv.WriteLine("time;side;upperArm;foreArm;hand;palm;thumb");
    }

    void OnDestroy()
    {
        if (csv != null) csv.Close();
    }

    private delegate Transform BoneGetter(string gretaName);

    private static Vector3 Dir(Transform root, Transform from, Transform to)
    {
        return root.InverseTransformDirection(to.position - from.position).normalized;
    }

    private static bool Measure(Transform root, BoneGetter bone, string side, Vector3[] dirs)
    {
        Transform arm = bone(side + "Arm"), fore = bone(side + "ForeArm"), hand = bone(side + "Hand");
        Transform index = bone(side + "HandIndex1"), middle = bone(side + "HandMiddle1"), pinky = bone(side + "HandPinky1");
        Transform thumb1 = bone(side + "HandThumb1"), thumb3 = bone(side + "HandThumb3");
        if (arm == null || fore == null || hand == null || index == null || middle == null || pinky == null || thumb1 == null || thumb3 == null)
            return false;
        dirs[0] = Dir(root, arm, fore);
        dirs[1] = Dir(root, fore, hand);
        dirs[2] = Dir(root, hand, middle);
        dirs[3] = Dir(root, pinky, index);
        dirs[4] = Dir(root, thumb1, thumb3);
        return true;
    }

    void LateUpdate()
    {
        if (cc5 == null || reference == null) return;
        StringBuilder line = new StringBuilder();
        foreach (string side in new[] { "Left", "Right" })
        {
            Vector3[] a = new Vector3[5], b = new Vector3[5];
            if (!Measure(cc5.transform, cc5.getBone, side, a) || !Measure(reference.transform, reference.getBone, side, b))
                continue;
            float[] d = new float[5];
            for (int i = 0; i < 5; i++) d[i] = Vector3.Angle(a[i], b[i]);

            if (side == "Left") { leftUpperArm = d[0]; leftForeArm = d[1]; leftHand = d[2]; leftPalm = d[3]; leftThumb = d[4]; }
            else { rightUpperArm = d[0]; rightForeArm = d[1]; rightHand = d[2]; rightPalm = d[3]; rightThumb = d[4]; }
            maxUpperArm = Mathf.Max(maxUpperArm, d[0]); maxForeArm = Mathf.Max(maxForeArm, d[1]);
            maxHand = Mathf.Max(maxHand, d[2]); maxPalm = Mathf.Max(maxPalm, d[3]); maxThumb = Mathf.Max(maxThumb, d[4]);

            line.Append(Time.time.ToString("F2")).Append(';').Append(side);
            foreach (float v in d) line.Append(';').Append(v.ToString("F1", System.Globalization.CultureInfo.InvariantCulture));
            line.AppendLine();
        }
        if (csv != null && line.Length > 0) csv.Write(line.ToString());
    }
}
