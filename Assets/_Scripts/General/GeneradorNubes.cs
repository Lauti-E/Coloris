using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneradorNubes : MonoBehaviour
{
    public GameObject prefabFondo; // Prefab a clonar (de su propia capa)
    
    private GameObject ultimoInstanciado;
    private float anchoVisual;
    private bool yaInstancio = false;

    void Start()
    {
        anchoVisual = CalcularAnchoVisual();
        ultimoInstanciado = this.gameObject;
    }

    void Update()
    {
        if (yaInstancio || Camera.main == null) return;

        float bordeDerechoCam = Camera.main.transform.position.x + (Camera.main.orthographicSize * Camera.main.aspect);
        float bordeDerechoEste = transform.position.x + (anchoVisual / 2f);

        if (this.gameObject == ultimoInstanciado && bordeDerechoCam >= bordeDerechoEste - 1f)
        {
            Vector3 nuevaPos = transform.position + new Vector3(anchoVisual, 0f, 0f);
            GameObject nuevo = Instantiate(prefabFondo, nuevaPos, transform.rotation);

            GeneradorNubes scriptNuevo = nuevo.GetComponent<GeneradorNubes>();
            if (scriptNuevo != null)
            {
                scriptNuevo.ultimoInstanciado = nuevo;
                scriptNuevo.anchoVisual = anchoVisual;
            }

            yaInstancio = true;
        }
    }

    float CalcularAnchoVisual()
    {
        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
        if (renderers.Length == 0) return 0f;

        float minX = float.MaxValue;
        float maxX = float.MinValue;

        foreach (var r in renderers)
        {
            minX = Mathf.Min(minX, r.bounds.min.x);
            maxX = Mathf.Max(maxX, r.bounds.max.x);
        }

        return maxX - minX;
    }
}
