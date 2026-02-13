using TMPro;
using UnityEngine;

public class HealthHUDUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerHpHUD;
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
        playerHpHUD.text = currentHp+"/"+maxHp;
    }
}
