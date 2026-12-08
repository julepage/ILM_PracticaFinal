
using UnityEngine;

public class coche : MonoBehaviour
{
    public SoftMeshLight script;
    public float minImpactImpulse = 0.5f;
    public float strength = 0.05f;
    public float maxDistance = 1.0f;
    public bool updateCollider = true;
    public LayerMask deformLayers;
    public bool reset = false;

    [Header("Sonidos")]
    public float fuerzaImpactoHeavy = 10f;

    void OnCollisionEnter(Collision c)
    {
        if (c.contactCount == 0) return;

        float impulse = c.impulse.magnitude;
        Debug.Log("CHOQUE DETECTADO. Fuerza: " + impulse);

        if (impulse < minImpactImpulse) return;

        if ((deformLayers.value & (1 << c.gameObject.layer)) == 0)
            return;

        // Sonido del impacto
        if (AudioManager.Instance != null)
        {
            if (impulse >= fuerzaImpactoHeavy)
                AudioManager.Instance.ReproducirImpactoHeavy();
            else
                AudioManager.Instance.ReproducirImpactoSoft();
        }

        ContactPoint cp = c.GetContact(0);

        float dynamicStrength = strength * Mathf.Clamp(impulse * 0.1f, 1f, 5f);
        float dynamicDistance = maxDistance * Mathf.Clamp(impulse * 0.05f, 1f, 3f);

        script.DeformMeshAsync(cp.point, -cp.normal, dynamicStrength, dynamicDistance);
    }
}
