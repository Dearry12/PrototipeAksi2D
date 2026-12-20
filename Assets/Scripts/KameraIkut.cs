using UnityEngine;

public class KameraIkut : MonoBehaviour
{
    public Transform target;
    public float kehalusan = 0.15f;
    public Vector3 offset = new Vector3(0f, 1.5f, -10f);

    private Vector3 kecepatanSaatIni;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 posisiTujuan = target.position + offset;
        transform.position = Vector3.SmoothDamp(
            transform.position,
            posisiTujuan,
            ref kecepatanSaatIni,
            kehalusan
        );
    }
}
