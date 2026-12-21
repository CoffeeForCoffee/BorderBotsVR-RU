param([switch]$Remove,[string]$Game)
$ErrorActionPreference='Stop'
$original='dc2a3606bd086c3cc25730b5b6d8c7e63c0bc4cf6977e5bd843e6d9731db2657'
$modified='6c7b1894b998d1800eec78fecdc1de3b3a5bae5225757d07a8c4d346d3e6d34e'
if(!$Game){
 foreach($dir in @($PSScriptRoot,(Split-Path $PSScriptRoot))){
  if(Test-Path -LiteralPath "$dir\Border Bots VR.exe"){$Game=$dir;break}
 }
}
if(!$Game -or !(Test-Path -LiteralPath "$Game\Border Bots VR.exe")){throw 'Extract the mod folder inside Border Bots VR.'}
if(Get-Process -Name 'Border Bots VR' -ErrorAction SilentlyContinue){throw 'Close Border Bots VR first.'}
$m=Join-Path $Game 'Border Bots VR_Data\Managed'
$target=Join-Path $m 'Unity.TextMeshPro.dll'
$backup="$target.bbru-original"
function FileHash($p){(Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash}
$current=FileHash $target
if($current -ne $original -and $current -ne $modified){throw 'Unknown game version. No changes made.'}
if($Remove){
 if($current -eq $modified){
  if((FileHash $backup) -ne $original){throw 'Invalid backup. Use Steam Verify files.'}
  [IO.File]::Replace($backup,$target,"$target.bbru-removed")
  if((FileHash $target) -ne $original){throw 'Check failed. Use Steam Verify files.'}
  Remove-Item -LiteralPath "$target.bbru-removed"
 }
 foreach($name in 'BorderRu.dll','BorderRu.txt'){
  $path=Join-Path $m $name
  if((Test-Path -LiteralPath $path) -and (FileHash $path) -eq (FileHash "$PSScriptRoot\$name")){Remove-Item -LiteralPath $path}
 }
 Write-Host 'Original text library restored.'
 exit
}
if($current -eq $modified){
 $dll=Join-Path $m 'BorderRu.dll'
 $old=FileHash $dll
 $sameDll=$old -eq (FileHash "$PSScriptRoot\BorderRu.dll")
 if(!$sameDll -and $old -ne '26F68539E47C7C9ED6CCB736424DBF2AEE7D8F08F4BC0D90845C951E4BAC22A6' -and $old -ne '32300F11D5C2BCF1C0FCF223FACBC42116C1C5FD9EEE046BE73DFC6A3DC23166' -and $old -ne '6DF3127F057E84EDCB50340872DACC24C51FB842A634226022462571F9263EBD' -or (FileHash $backup) -ne $original){throw 'Unexpected mod or backup. No changes made.'}
 $table=Join-Path $m 'BorderRu.txt'
 $source=Join-Path $PSScriptRoot 'BorderRu.txt'
 $known=@('1F6FD726872289ACD8440D47F23BB591C45871CC7352B93219529093874FEC0F','393CA197D5CC46E7C597D0BDE3A5AF9988555CAA61979C675238175DA001A717','66C00CC95A4C93E1DCE2D28B75810E611D3A230B1FE667E0FDEE062680E6BF23','213FEEADB4CF864EF2121851372CB7448F0DF338626225199D878B4492431501')
 $exists=Test-Path -LiteralPath $table
 if($exists){
  $hash=FileHash $table
  if($hash -ne (FileHash $source)){
   if($hash -notin $known){throw 'Custom BorderRu.txt detected. Back up and move it before updating. No changes made.'}
   $tempTable=Join-Path $m ([guid]::NewGuid().ToString()+'.tmp')
   [IO.File]::Copy($source,$tempTable)
   [IO.File]::Replace($tempTable,$table,"$tempTable.old")
   Remove-Item -LiteralPath "$tempTable.old"
  }
 }else{[IO.File]::Copy($source,$table)}
 if($sameDll){Write-Host 'Border Bots RU translation is up to date';exit}
 $tempDll=Join-Path $m ([guid]::NewGuid().ToString()+'.tmp')
 [IO.File]::Copy("$PSScriptRoot\BorderRu.dll",$tempDll)
 [IO.File]::Replace($tempDll,$dll,"$tempDll.old")
 Remove-Item -LiteralPath "$tempDll.old"
 Write-Host 'Border Bots RU updated'
 exit
}
foreach($p in @($backup,"$target.bbru-removed","$m\BorderRu.dll","$m\BorderRu.txt","$target.bbru-new")){
 if(Test-Path -LiteralPath $p){throw "Existing file: $p. No changes made."}
}
$data=[IO.File]::ReadAllBytes($target)
$stream=[IO.File]::OpenRead("$PSScriptRoot\text.patch")
$gz=[IO.Compression.GzipStream]::new($stream,[IO.Compression.CompressionMode]::Decompress)
$r=[IO.BinaryReader]::new($gz)
$buf=[IO.MemoryStream]::new()
try{
 while($true){
  $off=$r.ReadInt32()
  $n=$r.ReadInt32()
  if($n -eq 0){break}
  if($n -lt 0 -or $buf.Length+$n -gt 369152){throw 'Bad patch'}
  if($off -eq -1){$buf.Write($r.ReadBytes($n),0,$n)}else{$buf.Write($data,$off,$n)}
 }
}finally{$r.Dispose();$stream.Dispose()}
$tmp="$target.bbru-new"
try{
 [IO.File]::WriteAllBytes($tmp,$buf.ToArray())
 if((FileHash $tmp) -ne $modified){throw 'Patch did not match.'}
 foreach($name in 'BorderRu.dll','BorderRu.txt'){
  [IO.File]::Copy("$PSScriptRoot\$name","$m\$name")
 }
 [IO.File]::Replace($tmp,$target,$backup)
}finally{if(Test-Path -LiteralPath $tmp){Remove-Item -LiteralPath $tmp}}
Write-Host 'Border Bots RU installed. Select Spanish in Settings.'




