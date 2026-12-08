
using UnityEngine;

public class BallManager : MonoBehaviour
{
    public int lastPlayerTouched = 0;
    public float firstTouchTime = 0f;

    private void OnCollisionEnter(Collision collision)
    {
        // Reproducir sonido al golpear cualquier objeto
        float fuerzaImpacto = collision.relativeVelocity.magnitude;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ReproducirImpactoBalon(fuerzaImpacto);
        }

        // Detectar si el golpe lo ha dado un jugador
        int touchingPlayer = GetPlayerID(collision.transform);

        if (touchingPlayer == 0)
            return;

        if (touchingPlayer != lastPlayerTouched)
        {
            lastPlayerTouched = touchingPlayer;
            firstTouchTime = Time.time;

            AudioManager.Instance.CambiarJugadorConBalon(lastPlayerTouched);
        }
    }

    private int GetPlayerID(Transform objeto)
    {
        if (EsJugador(objeto, SpawnCoches.jugador1))
            return 1;

        if (EsJugador(objeto, SpawnCoches.jugador2))
            return 2;

        return 0;
    }

    private bool EsJugador(Transform objeto, GameObject jugador)
    {
        return jugador != null &&
               (objeto == jugador.transform ||
                objeto.IsChildOf(jugador.transform));
    }

    public float GetTimeSinceFirstTouch()
    {
        return Time.time - firstTouchTime;
    }

    public int GetClosestPlayer()
    {
        if (SpawnCoches.jugador1 == null ||
            SpawnCoches.jugador2 == null)
            return 0;

        float distancia1 = Vector3.Distance(
            transform.position,
            SpawnCoches.jugador1.transform.position
        );

        float distancia2 = Vector3.Distance(
            transform.position,
            SpawnCoches.jugador2.transform.position
        );

        if (distancia1 < distancia2) return 1;
        if (distancia2 < distancia1) return 2;

        return 0;
    }

    public void ResetPossession()
    {
        lastPlayerTouched = 0;
        firstTouchTime = 0f;
        AudioManager.Instance.CambiarJugadorConBalon(0);
    }

}
