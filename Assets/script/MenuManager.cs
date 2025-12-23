using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        StopMenuMusic();
        SceneManager.LoadScene("GameIntro");
    }
    void StopMenuMusic()
    {
        MenuMusic music = FindObjectOfType<MenuMusic>();
        if (music != null)
            music.StopMusic();
    }
    void StopMenuMusic1()
    {
        GameMusic music = FindObjectOfType<GameMusic>();
        if (music != null)
            music.StopMusic();
    }

    public void maingame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void GameScene()
    {
        SceneManager.LoadScene("scene1");
    }

    public void mscene1()
    {
        SceneManager.LoadScene("scene1.1");
    }

    public void mscene1_1()
    {
        SceneManager.LoadScene("scene2");
    }

    public void mscene1_11()
    {
        SceneManager.LoadScene("scene1.2");
    }

    public void mscene1_2()
    {
        SceneManager.LoadScene("scene2");
    }

    public void mscene2()
    {
        SceneManager.LoadScene("scene3");
    }

    public void mscene3()
    {
        SceneManager.LoadScene("scene4");
    }

    public void mscene4()
    {
        SceneManager.LoadScene("scene5");
    }

    public void mscene5()
    {
        SceneManager.LoadScene("scene5.1");
    }

    public void mscene5_1()
    {
        SceneManager.LoadScene("scene6");
    }

    public void mscene6()
    {
        SceneManager.LoadScene("scene7");
    }

    public void mscene7()
    {
        SceneManager.LoadScene("scene8");
    }

    public void mscene8()
    {
        SceneManager.LoadScene("scene9");
    }

    public void mscene9()
    {
        SceneManager.LoadScene("scene10");
    }

    public void mscene10()
    {
        SceneManager.LoadScene("scene11");
    }

    public void mscene11()
    {
        SceneManager.LoadScene("scene12");
    }

    public void mscene12()
    {
        SceneManager.LoadScene("scene13");
    }

    public void mscene13()
    {
        SceneManager.LoadScene("scene14");
    }

    public void mscene14()
    {
        SceneManager.LoadScene("scene15");
    }

    public void mscene14_1()
    {
        SceneManager.LoadScene("scene14.1");
    }

    public void mscene15()
    {
        SceneManager.LoadScene("scene16");
    }

    public void mscene16()
    {
        SceneManager.LoadScene("scene17");
    }

    public void mscene17()
    {
        SceneManager.LoadScene("scene18");
    }

    public void mscene18()
    {
        SceneManager.LoadScene("scene19");
    }

    public void mscene19()
    {
        SceneManager.LoadScene("scene20");
    }

    public void mscene20()
    {
        SceneManager.LoadScene("scene21");
    }

    public void mscene21()
    {
        SceneManager.LoadScene("scene22");
    }


    public void mscene22()
    {
        SceneManager.LoadScene("scene23");
    }

    public void mscene23()
    {
        SceneManager.LoadScene("scene24");
    }

    public void mscene24()
    {
        SceneManager.LoadScene("scene25");
    }

    public void mscene25()
    {
        SceneManager.LoadScene("scene26");
    }

    public void mscene26()
    {
        SceneManager.LoadScene("scene27");
    }

    public void mscene27()
    {
        SceneManager.LoadScene("scene28");
    }

    public void mscene28()
    {
        SceneManager.LoadScene("scene29");
    }

    public void mscene29()
    {
        SceneManager.LoadScene("scene30");
    }

    public void mscene30()
    {
        SceneManager.LoadScene("scene31");
    }

    public void mscene31()
    {
        SceneManager.LoadScene("scene32");
    }

    public void mscene32()
    {
        SceneManager.LoadScene("scene33");
    }

    public void mscene33()
    {
        SceneManager.LoadScene("scene34");
    }

    public void mscene34()
    {
        SceneManager.LoadScene("scene35");
    }

    public void mscene35()
    {
        SceneManager.LoadScene("scene36");
    }

    public void mscene36()
    {
        SceneManager.LoadScene("scene37");
    }

    public void mscene37()
    {
        SceneManager.LoadScene("scene38");
    }

    public void mscene38()
    {
        StopMenuMusic1();
        SceneManager.LoadScene("menu");
    }

    public void OpenAbout()
    {
        SceneManager.LoadScene("About");
    }

    public void OpenCredits()
    {
        SceneManager.LoadScene("Credits");
    }

    public void GoBack()
    {
        SceneManager.LoadScene("menu");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit"); // editor test
    }
}
