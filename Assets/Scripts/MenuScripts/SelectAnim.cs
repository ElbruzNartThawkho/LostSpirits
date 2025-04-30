using UnityEngine;

public class SelectAnim : MonoBehaviour
{
    public GameObject[] Btn3d;
    public Transform[] BtnPos;
    public Transform[] BtnSelectedPos;
    public int selected = -1;
    private void Update()
    {
        for (int i = 0; i < Btn3d.Length; i++)
        {
            try
            {
                if (Btn3d[i] != Btn3d[selected])
                {
                    Anim(Btn3d[i], BtnPos[i].transform.position);
                }
                else
                {
                    Anim(Btn3d[selected], BtnSelectedPos[i].position);
                }
            }
            catch { }
        }
    }

    void Anim(GameObject selected, Vector3 pos)
    {
        selected.transform.position = Vector3.Lerp(selected.transform.position, pos, 5 * Time.deltaTime);
    }
    public void SetSelectedID(int selected)
    {
        this.selected = selected;
    }
}
