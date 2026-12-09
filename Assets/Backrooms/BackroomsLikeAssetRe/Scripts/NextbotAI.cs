using UnityEngine;
using UnityEngine.AI;

public class NextbotAI : MonoBehaviour
{
    public enum Fase { NormalLetal, LentoTorpe, ModoFuria }
    public Fase faseActual = Fase.NormalLetal;

    [Header("Referencias")]
    public Transform jugador;
    public Transform[] puntosPatrulla;
    private NavMeshAgent agente;

    [Header("Tiempo de Partida")]
    public float tiempoPartida = 0f;

    [Header("Estado de Escondite y Ataque")]
    public bool jugadorEscondido = false;
    private bool estabaEscondidoAntes = false;
    private float cooldownAtaque = 0f;
    private float velocidadActual = 7.5f;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        agente.autoBraking = false;
        IrPuntoAleatorio();
    }

    void Update()
    {
        tiempoPartida += Time.deltaTime;
        if (cooldownAtaque > 0) cooldownAtaque -= Time.deltaTime;

        ActualizarFasePorTiempo();
        ComportamientoMovimiento();
    }

    void ActualizarFasePorTiempo()
    {
        if (tiempoPartida < 150f)
        {
            faseActual = Fase.NormalLetal;
            velocidadActual = 7.5f;
            agente.angularSpeed = 360f;
        }
        else if (tiempoPartida >= 150f && tiempoPartida < 180f)
        {
            faseActual = Fase.LentoTorpe;
            velocidadActual = 2.5f;
            agente.angularSpeed = 60f;
        }
        else
        {
            faseActual = Fase.ModoFuria;
            velocidadActual = 12f;
            agente.angularSpeed = 500f;
        }
        agente.speed = velocidadActual;
    }

    void ComportamientoMovimiento()
    {
        if (jugador == null) return;

        // Si el jugador acaba de entrar a un casillero, elige un destino random
        if (jugadorEscondido && !estabaEscondidoAntes)
        {
            IrPuntoAleatorio();
        }
        estabaEscondidoAntes = jugadorEscondido;

        // Mientras está escondido, patrulla puntos aleatorios
        if (jugadorEscondido)
        {
            if (agente.isOnNavMesh && !agente.pathPending && agente.remainingDistance < 1.5f)
            {
                IrPuntoAleatorio();
            }
            return;
        }

        // Busca el punto válido más cercano en un radio amplio de 15 metros (para ventanas y bordes)
        Vector3 destinoFinal = jugador.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(jugador.position, out hit, 15.0f, NavMesh.AllAreas))
        {
            destinoFinal = hit.position;
        }

        if (agente.isOnNavMesh)
        {
            if (faseActual == Fase.LentoTorpe)
            {
                if (Random.value < 0.05f) agente.SetDestination(destinoFinal);
            }
            else
            {
                agente.SetDestination(destinoFinal);
            }

            // Respaldo antibloqueo: si se queda quieto frente a una ventana o borde, lo mueve directo
            if (!agente.pathPending && agente.velocity.sqrMagnitude < 0.05f)
            {
                Vector3 dir = (destinoFinal - transform.position);
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.1f)
                {
                    agente.Move(dir.normalized * velocidadActual * Time.deltaTime);
                }
            }
        }
    }

    void IrPuntoAleatorio()
    {
        if (!agente.isOnNavMesh) return;

        if (puntosPatrulla != null && puntosPatrulla.Length > 0)
        {
            int indice = Random.Range(0, puntosPatrulla.Length);
            agente.SetDestination(puntosPatrulla[indice].position);
        }
        else
        {
            Vector3 direccionRandom = Random.insideUnitSphere * 30f + transform.position;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(direccionRandom, out hit, 30f, NavMesh.AllAreas))
            {
                agente.SetDestination(hit.position);
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player") || jugadorEscondido || cooldownAtaque > 0) return;

        SistemaSaludJugador salud = other.GetComponent<SistemaSaludJugador>();
        if (salud == null) return;

        if (faseActual == Fase.NormalLetal)
        {
            salud.RecibirDaño(100);
        }
        else if (faseActual == Fase.LentoTorpe)
        {
            salud.RecibirDaño(15);
            cooldownAtaque = 2f;
        }
        else if (faseActual == Fase.ModoFuria)
        {
            if (Random.value > 0.5f)
            {
                salud.RecibirDaño(12);
            }
            cooldownAtaque = 1.2f;
        }
    }
}

