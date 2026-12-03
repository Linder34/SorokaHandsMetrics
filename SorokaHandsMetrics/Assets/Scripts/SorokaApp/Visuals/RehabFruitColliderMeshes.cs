using UnityEngine;
using System.Collections.Generic;
public sealed class RehabFruitColliderMeshes : MonoBehaviour {
 public readonly List<Mesh> meshes=new List<Mesh>();
 private void OnDestroy(){foreach(var mesh in meshes)if(mesh!=null)Destroy(mesh);}
}
