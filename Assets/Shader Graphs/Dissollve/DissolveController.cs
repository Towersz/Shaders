using UnityEngine;


public class DissolveController : MonoBehaviour
{

    

    public Renderer rend;

    public float dissolveSpeed = 1f;
    private float dissolveAmount = 1f;
    private bool dissolving = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {
            dissolving = !dissolving;
        }

        if (dissolving == true)
        {
            dissolveAmount=Mathf.MoveTowards(dissolveAmount,0f, dissolveSpeed* Time.deltaTime);
        }
        else
        {
            dissolveAmount = Mathf.MoveTowards(dissolveAmount, 1f, dissolveSpeed * Time.deltaTime);
        }

        rend.material.SetFloat("_Cutoff", dissolveAmount);

        if (dissolveAmount <= 0.5f)
        {
            rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        else
        {
            rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        }
    }
}
