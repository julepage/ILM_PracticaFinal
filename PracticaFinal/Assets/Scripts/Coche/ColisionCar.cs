//Creditos a JohannHotzel por el codigo de deformacion de mallas en tiempo real sin shaders para poder comparar con una deformacion real.
// https://github.com/JohannHotzel/UnitySimplePhysics
/*
Licencia MIT

Copyright (c) 2025 Johann

Se concede permiso, de forma gratuita, a cualquier persona que obtenga una copia.
de este software y los archivos de documentación asociados (el "Software"), para tratar
en el Software sin restricción alguna, incluyendo sin limitación los derechos
usar, copiar, modificar, fusionar, publicar, distribuir, sublicenciar y/o vender
copias del Software y permitir a las personas a quienes se les proporciona el Software
provistos para hacerlo, sujeto a las siguientes condiciones:

El aviso de derechos de autor anterior y este aviso de permiso se incluirán en todos
copias o partes sustanciales del Software.

EL SOFTWARE SE PROPORCIONA "TAL CUAL", SIN GARANTÍA DE NINGÚN TIPO, EXPRESA O IMPLÍCITA.
IMPLÍCITAS, INCLUIDAS, ENTRE OTRAS, LAS GARANTÍAS DE COMERCIABILIDAD,
IDONEIDAD PARA UN PROPÓSITO PARTICULAR Y NO INFRACCIÓN. EN NINGÚN CASO SERÁ EL
LOS AUTORES O TITULARES DE LOS DERECHOS DE AUTOR NO SERÁN RESPONSABLES DE NINGUNA RECLAMACIÓN, DAÑOS U OTRO
RESPONSABILIDAD, YA SEA EN UNA ACCIÓN CONTRACTUAL, EXTRACONTRACTUAL O DE OTRO TIPO, DERIVADA DE,
DERIVADO DE O EN RELACIÓN CON EL SOFTWARE O EL USO U OTRAS TRANSACCIONES EN EL
SOFTWARE.
 */

using UnityEngine;
using System.Collections.Generic;

public class CollisionCar : MonoBehaviour
{
    public float baseRadius = 0.5f;
    public float baseStrength = 0.15f;
    public float minDamageForce = 5f;
    public float maxStrengthLimit = 0.6f;

    [Range(0.1f, 2f)] public float shockwaveExpansion = 0.5f;
    [Range(0.1f, 1f)] public float fusionDistanceFactor = 0.7f;

    private List<Material> materialesHijos = new List<Material>();

    private const int MAX_IMPACTS = 64;

    private List<Vector3> padreLocalImpacts = new List<Vector3>();
    private List<Vector3> padreLocalDirections = new List<Vector3>();
    private List<float> impactRadii = new List<float>();
    private List<float> impactStrengths = new List<float>();

    private Vector4[] worldPositionsArray = new Vector4[MAX_IMPACTS];
    private Vector4[] worldDirectionsArray = new Vector4[MAX_IMPACTS];
    private Vector4[] datosImpacto = new Vector4[MAX_IMPACTS];

    void Start()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer rend in renderers)
        {
            if (rend != null && rend.material != null)
            {
                Material matInstance = rend.material;
                matInstance.SetInt("_ImpactCount", 0);
                materialesHijos.Add(matInstance);

                Bounds cajaGigante = new Bounds(Vector3.zero, new Vector3(500f, 500f, 500f));

                MeshFilter meshFilter = rend.GetComponent<MeshFilter>();
                if (meshFilter != null && meshFilter.mesh != null)
                {
                    meshFilter.mesh.bounds = cajaGigante;
                }

                SkinnedMeshRenderer skinnedRenderer = rend.GetComponent<SkinnedMeshRenderer>();
                if (skinnedRenderer != null)
                {
                    skinnedRenderer.localBounds = cajaGigante;
                }
            }
        }
    }

    void OnCollisionEnter(Collision c)
    {
        if (c.contactCount == 0 || materialesHijos.Count == 0) return;

        float collisionForce = c.relativeVelocity.magnitude;
        if (collisionForce < minDamageForce) return;

        float forceFactor = collisionForce / minDamageForce;

        float dynamicRadius = baseRadius * Mathf.Clamp(1f + (forceFactor * shockwaveExpansion), 1f, 3.5f);
        float dynamicStrength = Mathf.Min(baseStrength * forceFactor, maxStrengthLimit);

        ContactPoint contact = c.GetContact(0);
        Vector3 worldHitPoint = contact.point;
        Vector3 worldKeyDirection = contact.normal;

        Vector3 puntoLocalPadre = transform.InverseTransformPoint(worldHitPoint);
        Vector3 dirLocalPadre = transform.InverseTransformDirection(worldKeyDirection);

        bool golpeFusionado = false;
        float distanciaMinimaFusion = baseRadius * fusionDistanceFactor;

        for (int i = 0; i < padreLocalImpacts.Count; i++)
        {
            if (Vector3.Distance(padreLocalImpacts[i], puntoLocalPadre) < distanciaMinimaFusion)
            {
                impactStrengths[i] = Mathf.Min(impactStrengths[i] + (dynamicStrength * 0.4f), maxStrengthLimit);
                impactRadii[i] = Mathf.Max(impactRadii[i], dynamicRadius);
                padreLocalDirections[i] = (padreLocalDirections[i] + dirLocalPadre).normalized;

                golpeFusionado = true;
                break;
            }
        }

        if (!golpeFusionado)
        {
            if (padreLocalImpacts.Count >= MAX_IMPACTS)
            {
                padreLocalImpacts.RemoveAt(0);
                padreLocalDirections.RemoveAt(0);
                impactRadii.RemoveAt(0);
                impactStrengths.RemoveAt(0);
            }

            padreLocalImpacts.Add(puntoLocalPadre);
            padreLocalDirections.Add(dirLocalPadre);
            impactRadii.Add(dynamicRadius);
            impactStrengths.Add(dynamicStrength);
        }
    }

    void Update()
    {
        if (materialesHijos.Count == 0 || padreLocalImpacts.Count == 0) return;

        for (int i = 0; i < MAX_IMPACTS; i++)
        {
            if (i < padreLocalImpacts.Count)
            {
                Vector3 worldPos = transform.TransformPoint(padreLocalImpacts[i]);
                Vector3 worldDir = transform.TransformDirection(padreLocalDirections[i]);

                worldPositionsArray[i] = new Vector4(worldPos.x, worldPos.y, worldPos.z, 1f);
                worldDirectionsArray[i] = new Vector4(worldDir.x, worldDir.y, worldDir.z, 0f);
                datosImpacto[i] = new Vector4(impactRadii[i], impactStrengths[i], 0f, 0f);
            }
            else
            {
                worldPositionsArray[i] = Vector4.zero;
                worldDirectionsArray[i] = Vector4.zero;
                datosImpacto[i] = Vector4.zero;
            }
        }

        foreach (Material mat in materialesHijos)
        {
            mat.SetInt("_ImpactCount", padreLocalImpacts.Count);
            mat.SetVectorArray("_ImpactPos", worldPositionsArray);
            mat.SetVectorArray("_ImpactDir", worldDirectionsArray);
            mat.SetVectorArray("_ImpactData", datosImpacto);
        }
    }
}