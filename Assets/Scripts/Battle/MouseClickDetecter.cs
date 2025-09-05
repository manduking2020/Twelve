using UnityEngine;

namespace GuildMaster
{
    public class MouseClickDetecter : MonoBehaviour
    {
        void Update()
        {
            if (Input.GetMouseButtonDown(0)) // ?? ??? ??
            {
                // ??? ??? ?? ??? ??
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

                // ?? ??? 2D Raycast ??
                RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

                if (hit.collider != null)
                {
                    Debug.Log("??? ????: " + hit.collider.name);
                }
                else
                {
                    Debug.Log("?? ????? ???? ??");
                }
            }
        }
    }
}
