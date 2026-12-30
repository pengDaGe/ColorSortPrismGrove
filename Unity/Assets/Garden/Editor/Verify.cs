using System;
using System.IO;
using UnityEngine;
using UnityEditor;
namespace Garden {
public static class Verify {
 [MenuItem("Garden/Verify campaign")]
 public static void Run(){
  var data=JsonUtility.FromJson<Campaign>(Resources.Load<TextAsset>("Campaign").text);
  if(data.version!="cascade/2.0"||data.cfg.props.extra.price!=180)throw new Exception("Bad baseline config");
  int count=0,steps=0;
  foreach(var line in File.ReadLines(Path.Combine(Application.dataPath,"../../Tests/paths.tsv"))){
   var fields=line.Split('\t');var l=data.stages[count/3].variants[count%3];
   if(fields[0]!=l.id)throw new Exception("ID mismatch "+l.id);
   var b=new Board(l);
   foreach(var triple in fields[1].Split(' ')){
    var v=Array.ConvertAll(triple.Split(','),int.Parse);
    if(b.Move(l,v[0],v[1])!=v[2])throw new Exception("Move mismatch "+l.id);
    steps++;
   }
   if(!b.Won(l))throw new Exception("Not won "+l.id);
   count++;
  }
  if(count!=data.stages.Length*3)throw new Exception("Coverage");
  Debug.Log("GARDEN_OK boards="+count+" moves="+steps);
 }
}
}
