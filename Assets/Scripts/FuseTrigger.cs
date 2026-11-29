using UnityEngine;

public class FuseTrigger : MonoBehaviour
{
    public FuseManager fuseManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OpenFusePanel()
    {
        if (fuseManager != null)
        {
            fuseManager.Open();
        }
    }
    
}
