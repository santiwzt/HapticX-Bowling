using UnityEngine;

[RequireComponent(typeof(OVRSkeleton))]
public class DetectorAgarreMano : MonoBehaviour
{
    [Header("Sensibilidad del puño cerrado")]
    [SerializeField] private float _umbralFlexionGrados = 35f;
    [SerializeField] private int _dedosMinimosFlexionados = 3;

    [Header("Qué tan cerca hay que estar de algo para agarrarlo")]
    [SerializeField] private float _distanciaMaximaAgarre = 1f;

    private OVRSkeleton _skeleton;
    private OVRBone _huesoMuñeca;

    private static readonly OVRSkeleton.BoneId[] IndiceIds = { OVRSkeleton.BoneId.Hand_Index1, OVRSkeleton.BoneId.Hand_Index2, OVRSkeleton.BoneId.Hand_Index3 };
    private static readonly OVRSkeleton.BoneId[] MedioIds = { OVRSkeleton.BoneId.Hand_Middle1, OVRSkeleton.BoneId.Hand_Middle2, OVRSkeleton.BoneId.Hand_Middle3 };
    private static readonly OVRSkeleton.BoneId[] AnularIds = { OVRSkeleton.BoneId.Hand_Ring1, OVRSkeleton.BoneId.Hand_Ring2, OVRSkeleton.BoneId.Hand_Ring3 };
    private static readonly OVRSkeleton.BoneId[] MeniqueIds = { OVRSkeleton.BoneId.Hand_Pinky1, OVRSkeleton.BoneId.Hand_Pinky2, OVRSkeleton.BoneId.Hand_Pinky3 };

    private OVRBone[][] _huesosPorDedo;
    private Quaternion[][] _rotacionesReposoPorDedo;
    private bool _poseReposoCapturada = false;

    private PelotaVR _objetoAgarrado = null;

    private Vector3 _posicionAnterior;
    private Vector3 _velocidadActual;

    private float _cronometroLog = 0f;

    private void Awake()
    {
        _skeleton = GetComponent<OVRSkeleton>();
        Debug.Log("DIAG " + gameObject.name + ": Awake() ejecutado. OVRSkeleton encontrado: " + (_skeleton != null));
    }

    private void Update()
    {
        _cronometroLog += Time.deltaTime;
        bool tocaLoguear = _cronometroLog >= 1f;
        if (tocaLoguear) _cronometroLog = 0f;

        if (!_skeleton.IsInitialized || !_skeleton.IsDataValid || !_skeleton.IsDataHighConfidence)
        {
            if (tocaLoguear)
            {
                Debug.Log("DIAG " + gameObject.name + ": esperando esqueleto. IsInitialized=" + _skeleton.IsInitialized
                    + " IsDataValid=" + _skeleton.IsDataValid + " IsDataHighConfidence=" + _skeleton.IsDataHighConfidence);
            }
            return;
        }

        if (!_poseReposoCapturada)
        {
            CapturarPoseReposo();
            _posicionAnterior = PosicionManoReal();
            Debug.Log("DIAG " + gameObject.name + ": pose de reposo capturada.");
            return;
        }

        Vector3 posicionActual = PosicionManoReal();
        _velocidadActual = (posicionActual - _posicionAnterior) / Time.deltaTime;
        _posicionAnterior = posicionActual;

        bool puñoActual = ManoEstaCerrada();

        if (tocaLoguear)
        {
            Debug.Log("DIAG " + gameObject.name + ": puño cerrado = " + puñoActual);
        }

        if (_objetoAgarrado == null)
        {
            if (puñoActual)
            {
                PelotaVR pelotaCercana = BuscarPelotaCercana(posicionActual);
                if (pelotaCercana != null)
                {
                    Debug.Log("DIAG " + gameObject.name + ": ¡AGARRANDO " + pelotaCercana.name + "!");
                    _objetoAgarrado = pelotaCercana;
                    _objetoAgarrado.Agarrar(_huesoMuñeca.Transform);
                }
            }
        }
        else
        {
            if (!puñoActual)
            {
                _objetoAgarrado.Soltar(_velocidadActual);
                _objetoAgarrado = null;
            }
        }
    }

    private Vector3 PosicionManoReal()
    {
        return _huesoMuñeca != null ? _huesoMuñeca.Transform.position : transform.position;
    }

    private bool ManoEstaCerrada()
    {
        int dedosFlexionados = 0;

        for (int dedo = 0; dedo < _huesosPorDedo.Length; dedo++)
        {
            float flexionDedo = 0f;
            for (int hueso = 0; hueso < _huesosPorDedo[dedo].Length; hueso++)
            {
                flexionDedo += Quaternion.Angle(_rotacionesReposoPorDedo[dedo][hueso], _huesosPorDedo[dedo][hueso].Transform.localRotation);
            }

            if (flexionDedo >= _umbralFlexionGrados)
            {
                dedosFlexionados++;
            }
        }

        return dedosFlexionados >= _dedosMinimosFlexionados;
    }

    private PelotaVR BuscarPelotaCercana(Vector3 posicionMano)
    {
        PelotaVR[] pelotas = FindObjectsOfType<PelotaVR>();
        foreach (PelotaVR pelota in pelotas)
        {
            float distancia = Vector3.Distance(posicionMano, pelota.transform.position);
            if (pelota.EstaLibre() && distancia <= _distanciaMaximaAgarre)
            {
                return pelota;
            }
        }
        return null;
    }

    private void CapturarPoseReposo()
    {
        _huesoMuñeca = BuscarHueso(OVRSkeleton.BoneId.Hand_WristRoot);

        OVRSkeleton.BoneId[][] gruposDeDedos = { IndiceIds, MedioIds, AnularIds, MeniqueIds };

        _huesosPorDedo = new OVRBone[gruposDeDedos.Length][];
        _rotacionesReposoPorDedo = new Quaternion[gruposDeDedos.Length][];

        for (int dedo = 0; dedo < gruposDeDedos.Length; dedo++)
        {
            _huesosPorDedo[dedo] = new OVRBone[gruposDeDedos[dedo].Length];
            _rotacionesReposoPorDedo[dedo] = new Quaternion[gruposDeDedos[dedo].Length];

            for (int hueso = 0; hueso < gruposDeDedos[dedo].Length; hueso++)
            {
                OVRBone bone = BuscarHueso(gruposDeDedos[dedo][hueso]);
                _huesosPorDedo[dedo][hueso] = bone;
                _rotacionesReposoPorDedo[dedo][hueso] = bone.Transform.localRotation;
            }
        }

        _poseReposoCapturada = true;
    }

    private OVRBone BuscarHueso(OVRSkeleton.BoneId id)
    {
        foreach (var bone in _skeleton.Bones)
        {
            if (bone.Id == id) return bone;
        }
        Debug.LogError("DIAG " + gameObject.name + ": No se encontró el hueso " + id + " en el esqueleto.");
        return null;
    }
}