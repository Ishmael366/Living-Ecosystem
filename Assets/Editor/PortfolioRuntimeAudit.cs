using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
[InitializeOnLoad] public static class PortfolioRuntimeAudit {
 static double start;
 static PortfolioRuntimeAudit(){if(SessionState.GetBool("PortfolioRuntimeAudit",false)){start=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}}
 public static void Run(){SessionState.SetBool("PortfolioRuntimeAudit",true);EditorSceneManager.OpenScene("Assets/Scenes/Terrain.unity");start=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
 static void Tick(){if(EditorApplication.timeSinceStartup-start<12)return;SessionState.SetBool("PortfolioRuntimeAudit",false);EditorApplication.update-=Tick;Debug.Log("PORTFOLIO_RUNTIME_AUDIT_DONE");EditorApplication.Exit(0);}
}
