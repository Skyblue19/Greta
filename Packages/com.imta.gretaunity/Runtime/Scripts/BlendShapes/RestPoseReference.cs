using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// Reference rest pose for Greta's BAP animation.
//
// BapMapper adds every gesture on top of the rest pose captured at startup: the world direction of each body
// segment at rest decides where the gesture takes it. A CC5 character must therefore start from the same rest
// pose as the classic (Autodesk) characters, or the difference shows in every gesture.
//
// The reference is the position of every joint of Camille at rest, in her root space, saved in
// the package's Resources/GretaUnity/GretaReferenceRestPose.txt (a project can override it with a file of the
// same name in its StreamingAssets). At startup each CC5 joint is turned so that the direction towards
// its next joint(s) matches the reference. Only directions are used, so the character's size does not matter.
public static class RestPoseReference
{
    public const string FileName = "GretaReferenceRestPose.txt";

    // Where Save writes by default: the project's StreamingAssets, which overrides the package's file.
    public static string FilePath { get { return Path.Combine(Application.streamingAssetsPath, FileName); } }

    // The reference used at runtime (see BlendShapes.ConfigFileReaders.LoadText for the lookup order).
    public static Dictionary<string, Vector3> LoadDefault()
    {
        return Parse(BlendShapes.ConfigFileReaders.LoadText(Path.GetFileNameWithoutExtension(FileName)));
    }

    // Joints left to their own rest orientation:
    // - Trunk (hips, spine, neck, head, clavicles): CC5 and Autodesk place these joints differently along the body,
    //   so matching the directions between them bends the character (hunched back) instead of matching a posture.
    //   Greta moves them by small angles relative to the rest pose, and the arms below are matched in world space.
    // - Feet and toes: Camille wears heels, Greta hardly moves the feet.
    // - Eyes: driven by FAP, not BAP.
    // - Roll and "V" bones: twist helpers, they follow their main bone.
    public static bool IsCalibrated(string gretaName)
    {
        if (!IsJoint(gretaName)) return false;
        if (gretaName == "Hips" || gretaName.StartsWith("Spine") || gretaName.StartsWith("Neck") || gretaName == "Head"
            || gretaName.EndsWith("Shoulder")) return false;
        if (gretaName.EndsWith("Foot") || gretaName.EndsWith("ToeBase")) return false;
        if (gretaName.EndsWith("Eye")) return false;
        return true;
    }

    // Joints usable as the end of a segment.
    public static bool IsJoint(string gretaName)
    {
        return !gretaName.Contains("Roll") && !(gretaName.EndsWith("V") && gretaName.StartsWith("Spine"));
    }

    // Save the rest pose of a classic character: every joint position, in its root space.
    public static void Save(GretaCharacterAnimator reference, string path)
    {
        Transform root = reference.transform;
        using (StreamWriter w = new StreamWriter(path))
        {
            w.WriteLine("# Greta reference rest pose: joint positions in the character root space (metres).");
            w.WriteLine("# Measured on " + reference.name + " after its T-pose to N-pose correction. Name x y z");
            foreach (Transform t in reference._characterMesh.GetComponentsInChildren<Transform>(true))
            {
                Vector3 p = root.InverseTransformPoint(t.position);
                w.WriteLine(t.name + " " + p.x.ToString("R", CultureInfo.InvariantCulture) + " "
                    + p.y.ToString("R", CultureInfo.InvariantCulture) + " " + p.z.ToString("R", CultureInfo.InvariantCulture));
            }
        }
    }

    public static Dictionary<string, Vector3> Load(string path)
    {
        return File.Exists(path) ? Parse(File.ReadAllText(path)) : new Dictionary<string, Vector3>();
    }

    public static Dictionary<string, Vector3> Parse(string text)
    {
        Dictionary<string, Vector3> joints = new Dictionary<string, Vector3>();
        if (text == null) return joints;
        foreach (string line in text.Replace("\r", "").Split('\n'))
        {
            if (line.StartsWith("#")) continue;
            string[] f = line.Split(' ');
            if (f.Length != 4) continue;
            joints[f[0]] = new Vector3(float.Parse(f[1], CultureInfo.InvariantCulture),
                                       float.Parse(f[2], CultureInfo.InvariantCulture),
                                       float.Parse(f[3], CultureInfo.InvariantCulture));
        }
        return joints;
    }

    // A calibrated joint and the joints its direction is measured towards.
    public class Segment
    {
        public string bone;
        public string[] targets;   // nearest Greta joints below it in the CC5 hierarchy
        public string tip;         // for a last phalanx without a CC5 child: the reference joint after it
    }

    // Segments of a CC5 character, parents first.
    public static List<Segment> Segments(IEnumerable<string> gretaNames, Func<string, Transform> bone,
                                         Dictionary<string, Vector3> reference)
    {
        List<string> joints = gretaNames.Where(n => IsJoint(n) && bone(n) != null && reference.ContainsKey(n)).Distinct().ToList();
        List<Segment> result = new List<Segment>();
        foreach (string name in joints.Where(IsCalibrated).OrderBy(n => Depth(bone(n))))
        {
            Transform t = bone(name);
            List<string> below = joints.Where(o => o != name && bone(o) != t && bone(o).IsChildOf(t)).ToList();
            string[] nearest = below.Where(o => !below.Any(m => m != o && bone(m) != bone(o)
                                                            && bone(o).IsChildOf(bone(m)))).ToArray();
            Segment s = new Segment { bone = name, targets = nearest };
            if (nearest.Length == 0)
            {
                string next = NextPhalanx(name);
                if (next != null && reference.ContainsKey(next)) s.tip = next;
                else continue;
            }
            result.Add(s);
        }
        return result;
    }

    private static int Depth(Transform t)
    {
        int d = 0;
        for (Transform p = t.parent; p != null; p = p.parent) d++;
        return d;
    }

    // "LeftHandIndex3" -> "LeftHandIndex4"
    private static string NextPhalanx(string name)
    {
        char last = name[name.Length - 1];
        if (!name.Contains("Hand") || !char.IsDigit(last)) return null;
        return name.Substring(0, name.Length - 1) + (char)(last + 1);
    }
}
