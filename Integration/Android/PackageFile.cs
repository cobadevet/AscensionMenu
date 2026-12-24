using Android.Content;
using Android.Database;
using Android.OS;
using Uri=Android.Net.Uri;
namespace AscensionMobile;
[ContentProvider(new[]{"dev.cobadevet.ascensionbridge.game"},Exported=false,GrantUriPermissions=true)]
public sealed class PackageFile : ContentProvider {
 public const string Location="content://dev.cobadevet.ascensionbridge.game/ascension.apk";
 public override bool OnCreate()=>true;
 public override string GetType(Uri uri)=>"application/vnd.android.package-archive";
 Java.IO.File Output=>new(Context!.CacheDir,"play.apk");
 public override ParcelFileDescriptor OpenFile(Uri uri,string mode){
  if(uri.ToString()!=Location||mode!="r")throw new Java.IO.FileNotFoundException();
  return ParcelFileDescriptor.Open(Output,ParcelFileMode.ReadOnly)!;
 }
 public override ICursor? Query(Uri uri,string[]? projection,string? selection,string[]? args,string? sort){
  if(uri.ToString()!=Location)return null;
  var cols=(projection??new[]{"_display_name","_size"}).Where(c=>c is "_display_name" or "_size").ToArray();
  var cursor=new MatrixCursor(cols);
  var row=cursor.NewRow()!;
  foreach(var c in cols)row.Add(c=="_size"?new Java.Lang.Long(Output.Length()):new Java.Lang.String("ascension.apk"));
  return cursor;
 }
 public override Uri? Insert(Uri uri,ContentValues? values)=>throw new NotSupportedException();
 public override int Delete(Uri uri,string? where,string[]? args)=>throw new NotSupportedException();
 public override int Update(Uri uri,ContentValues? values,string? where,string[]? args)=>throw new NotSupportedException();
}

