using System.Reflection;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;
using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using I2.Loc;

public sealed class BorderRu : MonoBehaviour {
 static bool started;
 readonly Dictionary<string,string> map=new Dictionary<string,string>();
 TMP_FontAsset font;
 float next;
 public static void StartRu(){
  if(started)return;
  started=true;
  try{
   var obj=new GameObject("Border Bots RU");
   DontDestroyOnLoad(obj);
   obj.AddComponent<BorderRu>();
  }catch(Exception e){Debug.LogException(e);}
 }
 void Awake(){
  var path=Path.Combine(Application.dataPath,"Managed/BorderRu.txt");
  foreach(string line in File.ReadAllLines(path)){
   int pos=line.IndexOf('\t');
   if(pos>0)map[line.Substring(0,pos)]=line.Substring(pos+1).Replace("\\n","\n");
  }
  Debug.Log("Border Bots RU loaded: "+map.Count);
 }
 bool attempted;
 static void Field(TMP_FontAsset f,string name,object value){
  typeof(TMP_FontAsset).GetField(name,BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance).SetValue(f,value);
 }
 void PrepareFont(){
  const string letters="АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя";
  const int dim=1024,pad=8;
  const GlyphRenderMode mode=GlyphRenderMode.SDFAA;
  FontEngine.InitializeFontEngine();
  string folder=Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
  if(String.IsNullOrEmpty(folder))folder=Path.Combine(Environment.GetEnvironmentVariable("WINDIR"),"Fonts");
  foreach(string file in new[]{"arial.ttf","segoeui.ttf","tahoma.ttf"}){
   string path=Path.Combine(folder,file);
   if(!File.Exists(path))continue;
   if((int)FontEngine.LoadFontFace(path,72)!=0 && (int)FontEngine.LoadFontFace(File.ReadAllBytes(path),72)!=0)continue;
   var info=FontEngine.GetFaceInfo();
   var codes=new Dictionary<uint,uint>();
   var indices=new List<uint>();
   foreach(char c in letters+"«»№—–…°"){
    uint id;
    if(FontEngine.TryGetGlyphIndex(c,out id)&&id!=0){codes[c]=id;if(!indices.Contains(id))indices.Add(id);}
   }
   if(!Array.TrueForAll(letters.ToCharArray(),c=>codes.ContainsKey(c)))continue;
   var tex=new Texture2D(dim,dim,TextureFormat.Alpha8,false,true);
   tex.name="BorderRu Atlas";
   tex.LoadRawTextureData(new byte[dim*dim]);
   tex.Apply(false,false);
   var free=new List<GlyphRect>{new GlyphRect(0,0,dim-1,dim-1)};
   var used=new List<GlyphRect>();
   var add=typeof(FontEngine).GetMethod("TryAddGlyphsToTexture",BindingFlags.NonPublic|BindingFlags.Static,null,new Type[]{typeof(List<uint>),typeof(int),typeof(GlyphPackingMode),typeof(List<GlyphRect>),typeof(List<GlyphRect>),typeof(GlyphRenderMode),typeof(Texture2D),typeof(Glyph[]).MakeByRefType()},null);
   object[] args={indices,pad,GlyphPackingMode.BestShortSideFit,free,used,mode,tex,null};
   if(!(bool)add.Invoke(null,args)){Destroy(tex);continue;}
   tex.Apply(false,false);
   var f=ScriptableObject.CreateInstance<TMP_FontAsset>();
   f.name="BorderRu Cyrillic";
   Field(f,"m_Version","1.1.0");
   Field(f,"m_AtlasWidth",dim);Field(f,"m_AtlasHeight",dim);
   Field(f,"m_AtlasPadding",pad);Field(f,"m_AtlasRenderMode",mode);
   f.faceInfo=info;
   f.atlasPopulationMode=AtlasPopulationMode.Static;
   f.atlasTextures=new[]{tex};
   var mat=new Material(TMP_Settings.defaultFontAsset.material);
   mat.name="BorderRu SDF";
   mat.mainTexture=tex;
   mat.SetFloat("_TextureWidth",dim);mat.SetFloat("_TextureHeight",dim);
   mat.SetFloat("_GradientScale",pad+1);
   f.material=mat;
   f.hideFlags=mat.hideFlags=tex.hideFlags=HideFlags.DontUnloadUnusedAsset;
   var glyphs=new Dictionary<uint,Glyph>();
   foreach(var glyph in (Glyph[])args[7]){
    if(glyph==null)break;
    glyphs[glyph.index]=glyph;
   }
   Field(f,"m_GlyphTable",new List<Glyph>(glyphs.Values));
   var chars=new List<TMP_Character>();
   foreach(var pair in codes)chars.Add(new TMP_Character(pair.Key,f,glyphs[pair.Value]));
   Field(f,"m_CharacterTable",chars);
   f.ReadFontAssetDefinition();
   if(!f.HasCharacters(letters))throw new Exception("Incomplete Russian alphabet");
   TMP_Settings.fallbackFontAssets.Insert(0,f);
   font=f;
   Debug.Log("Border Bots RU: 66/66 Cyrillic letters loaded from "+file);
   return;
  }
  throw new Exception("Border Bots RU: no usable Windows font in "+folder);
 }
 void Update(){
  if(Time.unscaledTime<next)return;
  next=Time.unscaledTime+2f;
  if(font==null && !attempted && TMP_Settings.defaultFontAsset!=null){attempted=true;
   try{
    PrepareFont();
   }catch(Exception e){Debug.LogException(e);}
  }
  int count=0;
  if(LocalizationManager.Sources==null)return;
  foreach(var source in LocalizationManager.Sources){
   if(source==null || source.mTerms==null)continue;
   int es=source.GetLanguageIndexFromCode("es",false,false);
   if(es<0)continue;
   foreach(var term in source.mTerms){
    string value;
    if(term==null || term.Term==null || term.Languages==null || term.Languages.Length<=es || !map.TryGetValue(term.Term,out value))continue;
    if(term.Languages[es]!=value){term.Languages[es]=value;count++;}
   }
  }
  if(count>0){Debug.Log("Border Bots RU applied: "+count);LocalizationManager.LocalizeAll(true);}
 }
}


