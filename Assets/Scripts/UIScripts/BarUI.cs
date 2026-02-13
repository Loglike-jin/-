using UnityEngine;
using UnityEngine.UI;

public class BarUI : MonoBehaviour
{
    [SerializeField] private Image barImage;
    //이건 디버깅 코드 연결전에 무조건 지울것
    [SerializeField] private float currentHpTest;
    //이건 디버깅 코드 연결전에 무조건 지울것
    [SerializeField] private float maxHpTest;
    //이건 디버깅 코드 연결전에 무조건 지울것
    private void Update()
    {
        SetBarUI(currentHpTest,maxHpTest);
    }

    public void SetBarUI(float currentHp, float maxHp)
    {
        barImage.fillAmount = currentHp/maxHp;
    }
}
