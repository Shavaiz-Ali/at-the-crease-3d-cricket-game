Add-Type -AssemblyName System.Speech
$voice = New-Object System.Speech.Synthesis.SpeechSynthesizer
$lines = @{
 Toss=@('Up goes the coin.','Time for the toss.')
 Four=@('Four runs!','Away to the rope!','Beautiful four!')
 Six=@('That is six!','Into the stands!','All the way for six!')
 Wicket=@('Out!','Another wicket falls.','Gone!')
 Result=@('And that ends the match.','That is the game.')
}
try {
 foreach($key in $lines.Keys){
  $folder=New-Item -ItemType Directory -Force -Path "Assets/Resources/Calls/$key"
  $i=0
  foreach($line in $lines[$key]){
   $i++
   $file=Join-Path $folder.FullName "call$i.wav"
   if(Test-Path -LiteralPath $file){continue}
   $voice.SetOutputToWaveFile($file)
   $voice.Speak($line)
   $voice.SetOutputToNull()
  }
 }
} finally {$voice.Dispose()}
