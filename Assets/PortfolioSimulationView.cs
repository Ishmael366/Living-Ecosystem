using UnityEngine;
public class PortfolioSimulationView : MonoBehaviour {
 Camera view;Vector3 center;float distance,angle;bool ready;
 [RuntimeInitializeOnLoadMethod]static void Init(){new GameObject("Browser simulation controls").AddComponent<PortfolioSimulationView>();}
 void Update(){
  if(!ready){var gen=FindObjectOfType<TerrainGeneration.TerrainGenerator>();var terrain=GameObject.Find("Terrain Mesh");MeshFilter largest=null;foreach(var f in FindObjectsOfType<MeshFilter>())if(f.sharedMesh&&(largest==null||f.sharedMesh.vertexCount>largest.sharedMesh.vertexCount))largest=f;
   if(largest&&largest.sharedMesh.vertexCount>100){view=Camera.main;center=largest.GetComponent<Renderer>().bounds.center;distance=Mathf.Max(largest.GetComponent<Renderer>().bounds.size.x,largest.GetComponent<Renderer>().bounds.size.z)*.85f;ready=view!=null;}}
  if(!ready)return;angle+=(Input.GetKey(KeyCode.RightArrow)?40:0)*Time.unscaledDeltaTime;angle-=(Input.GetKey(KeyCode.LeftArrow)?40:0)*Time.unscaledDeltaTime;
  distance*=Mathf.Exp(-Input.mouseScrollDelta.y*.1f);if(Input.GetKey(KeyCode.UpArrow))distance*=1-Time.unscaledDeltaTime;if(Input.GetKey(KeyCode.DownArrow))distance*=1+Time.unscaledDeltaTime;distance=Mathf.Clamp(distance,5,600);
  view.farClipPlane=2000;view.transform.position=center+Quaternion.Euler(0,angle,0)*new Vector3(0,distance*.8f,-distance);view.transform.LookAt(center);
 }
 void OnGUI(){GUI.Box(new Rect(10,10,320,28),"Arrows: orbit / zoom | Space: pause");if(Event.current.type==EventType.KeyDown&&Event.current.keyCode==KeyCode.Space)Time.timeScale=Time.timeScale==0?1:0;}
}
