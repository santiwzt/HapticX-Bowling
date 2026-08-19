using UnityEngine;

[RequireComponent(typeof(OVRSkeleton))]
public class DetectorFlexionDedos : MonoBehaviour
{
    public ControlGuante guante;

    [SerializeField] private float _umbralFlexionGrados = 35f;

    private OVRSkeleton _skeleton;

    private static readonly OVRSkeleton.BoneId[] IndiceIds = { OVRSkeleton.BoneId.Hand_Index1, OVRSkeleton.BoneId.Hand_Index2, OVRSkeleton.BoneId.Hand_Index3 };
    private static readonly OVRSkeleton.BoneId[] MedioIds = { OVRSkeleton.BoneId.Hand_Middle1, OVRSkeleton.BoneId.Hand_Middle2, OVRSkeleton.BoneId.Hand_Middle3 };
    private static readonly OVRSkeleton.BoneId[] AnularIds = { OVRSkeleton.BoneId.Hand_Ring1, OVRSkeleton.BoneId.Hand_Ring2, OVRSkeleton.BoneId.Hand_Ring3 };
    private static readonly OVRSkeleton.BoneId[] MeniqueIds = { OVRSkeleton.BoneId.Hand_Pinky1, OVRSkeleton.BoneId.Hand_Pinky2, OVRSkeleton.BoneId.Hand_Pinky3 };
    private static readonly OVRSkeleton.BoneId[] PulgarIds = { OVRSkeleton.BoneId.Hand_Thumb1, OVRSkeleton.BoneId.Hand_Thumb2, OVRSkeleton.BoneId.Hand_Thumb3 };

    private OVRBone[][] _huesosPorDedo;
    private Quaternion[][] _rotacionesReposoPorDedo;
    private bool[] _dedoFlexionadoAnterior;
    private bool _poseReposoCapturada = false;

    void Awake()
    {
        _skeleton = GetComponent<OVRSkeleton>();
    }

    void Update()
    {
        if (!_skeleton.IsInitialized || !_skeleton.IsDataValid || !_skeleton.IsDataHighConfidence)
            return;

        if (!_poseReposoCapturada)
        {
            CapturarPoseReposo();
            return;
        }

        for (int dedo = 0; dedo < _huesosPorDedo.Length; dedo++)
        {
            float flexion = 0f;
            for (int hueso = 0; hueso < _huesosPorDedo[dedo].Length; hueso++)
            {
                flexion += Quaternion.Angle(_rotacionesReposoPorDedo[dedo][hueso], _huesosPorDedo[dedo][hueso].Transform.localRotation);
            }

            bool flexionadoAhora = flexion >= _umbralFlexionGrados;

            if (flexionadoAhora && !_dedoFlexionadoAnterior[dedo])
            {
                EnviarComandoAgarre(dedo);
            }
            else if (!flexionadoAhora && _dedoFlexionadoAnterior[dedo])
            {
                EnviarComandoSuelta(dedo);
            }

            _dedoFlexionadoAnterior[dedo] = flexionadoAhora;
        }
    }

    void EnviarComandoAgarre(int dedo)
    {
        if (guante == null) return;
        switch (dedo)
        {
            case 0: guante.EnviarIndice(); break;
            case 1: guante.EnviarMayor(); break;
            case 2: guante.EnviarAnular(); break;
            case 3: guante.EnviarMenique(); break;
            case 4: guante.EnviarPulgar(); break;
        }
    }

    void EnviarComandoSuelta(int dedo)
    {
        if (guante == null) return;
        switch (dedo)
        {
            case 0: guante.EnviarExtIndice(); break;
            case 1: guante.EnviarExtMayor(); break;
            case 2: guante.EnviarExtAnular(); break;
            case 3: guante.EnviarExtMenique(); break;
            case 4: guante.EnviarExtPulgar(); break;
        }
    }

    void CapturarPoseReposo()
    {
        OVRSkeleton.BoneId[][] grupos = { IndiceIds, MedioIds, AnularIds, MeniqueIds, PulgarIds };
        _huesosPorDedo = new OVRBone[grupos.Length][];
        _rotacionesReposoPorDedo = new Quaternion[grupos.Length][];
        _dedoFlexionadoAnterior = new bool[grupos.Length];

        for (int dedo = 0; dedo < grupos.Length; dedo++)
        {
            _huesosPorDedo[dedo] = new OVRBone[grupos[dedo].Length];
            _rotacionesReposoPorDedo[dedo] = new Quaternion[grupos[dedo].Length];

            for (int hueso = 0; hueso < grupos[dedo].Length; hueso++)
            {
                OVRBone bone = BuscarHueso(grupos[dedo][hueso]);
                _huesosPorDedo[dedo][hueso] = bone;
                _rotacionesReposoPorDedo[dedo][hueso] = bone.Transform.localRotation;
            }
        }

        _poseReposoCapturada = true;
    }

    OVRBone BuscarHueso(OVRSkeleton.BoneId id)
    {
        foreach (var bone in _skeleton.Bones)
        {
            if (bone.Id == id) return bone;
        }
        Debug.LogError($"No se encontró el hueso {id} en el esqueleto.");
        return null;
    }
}