using UnityEngine;

public class TicTacToeManager : MonoBehaviour
{
    [Header("Prefabs y Materiales")]
    public GameObject prefabX;
    public GameObject prefabO;
    public Material materialCasilla;

    [Header("Configuración del Tablero")]
    public float tamanoCasilla = 0.22f;
    public float separacion = 0.25f;

    [Header("Referencia de Control")]
    public Transform manoDerecha;

    private int[] tablero = new int[9];
    private GameObject[] casillasObj = new GameObject[9];
    private GameObject[] fichasInstanciadas = new GameObject[9];
    private int turnoActual = 1; // 1 = X, 2 = O
    private bool juegoTerminado = false;

    void Start()
    {
        GenerarTablero();
    }

    void GenerarTablero()
    {
        for (int fila = 0; fila < 3; fila++)
        {
            for (int col = 0; col < 3; col++)
            {
                int index = fila * 3 + col;
                GameObject casilla = GameObject.CreatePrimitive(PrimitiveType.Cube);
                casilla.name = $"Casilla_{index}";
                casilla.transform.SetParent(transform);

                float x = (col - 1) * separacion;
                float y = (1 - fila) * separacion;
                casilla.transform.localPosition = new Vector3(x, y, 0f);
                casilla.transform.localScale = new Vector3(tamanoCasilla, tamanoCasilla, 0.03f);

                if (materialCasilla != null)
                    casilla.GetComponent<Renderer>().material = materialCasilla;

                casillasObj[index] = casilla;
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) || OVRInput.GetDown(OVRInput.Button.One))
        {
            ReiniciarJuego();
            return;
        }

        if (juegoTerminado) return;

        if (Input.GetMouseButtonDown(0) && Camera.main != null)
        {
            Ray rayMouse = Camera.main.ScreenPointToRay(Input.mousePosition);
            IntentarSeleccionar(rayMouse);
        }

        if (manoDerecha != null && OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger))
        {
            Ray rayControl = new Ray(manoDerecha.position, manoDerecha.forward);
            IntentarSeleccionar(rayControl);
        }
    }

    void IntentarSeleccionar(Ray ray)
    {
        if (Physics.Raycast(ray, out RaycastHit hit, 10f))
        {
            for (int i = 0; i < 9; i++)
            {
                if (hit.collider.gameObject == casillasObj[i])
                {
                    HacerJugada(i);
                    break;
                }
            }
        }
    }

    void HacerJugada(int index)
    {
        if (tablero[index] != 0 || juegoTerminado) return;

        tablero[index] = turnoActual;
        GameObject prefab = (turnoActual == 1) ? prefabX : prefabO;

        if (prefab != null)
        {
            Vector3 posFicha = casillasObj[index].transform.position - transform.forward * 0.06f;
            fichasInstanciadas[index] = Instantiate(prefab, posFicha, transform.rotation, transform);
        }

        if (VerificarGanador(turnoActual))
        {
            juegoTerminado = true;
            Debug.Log($"Gano el jugador {(turnoActual == 1 ? "X" : "O")}. Presiona R o A para reiniciar.");
            return;
        }

        if (TableroLleno())
        {
            juegoTerminado = true;
            Debug.Log("empate");
            return;
        }

        turnoActual = (turnoActual == 1) ? 2 : 1;
    }

    bool VerificarGanador(int jugador)
    {
        int[,] lineas = new int[,]
        {
            {0,1,2}, {3,4,5}, {6,7,8}, 
            {0,3,6}, {1,4,7}, {2,5,8},
            {0,4,8}, {2,4,6}
        };

        for (int i = 0; i < 8; i++)
        {
            if (tablero[lineas[i, 0]] == jugador &&
                tablero[lineas[i, 1]] == jugador &&
                tablero[lineas[i, 2]] == jugador)
            {
                return true;
            }
        }
        return false;
    }

    bool TableroLleno()
    {
        for (int i = 0; i < 9; i++)
            if (tablero[i] == 0) return false;
        return true;
    }

    public void ReiniciarJuego()
    {
        for (int i = 0; i < 9; i++)
        {
            tablero[i] = 0;
            if (fichasInstanciadas[i] != null)
                Destroy(fichasInstanciadas[i]);
        }
        turnoActual = 1;
        juegoTerminado = false;
        Debug.Log("Tablero reiniciado.");
    }
}