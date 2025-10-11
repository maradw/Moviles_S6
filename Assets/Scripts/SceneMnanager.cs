using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;
public class SceneMnanager : NetworkBehaviour
{
    //string sceneName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SceneChanger(string sceneName)
    {
        NetworkManager.Singleton.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }

}
