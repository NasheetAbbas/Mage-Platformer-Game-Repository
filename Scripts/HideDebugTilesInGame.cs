using UnityEngine;

public class HideDebugTilesInGame : MonoBehaviour
{//Makes things not render ingame but render in editor, easier for work
    [Header("Objects to Hide")]
    public Renderer rend;
    void Start()
    {
        rend = GetComponent<Renderer>();
        rend.enabled = false;
    }

}
