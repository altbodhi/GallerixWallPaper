module GallerixWallPaper.Utils

open FSharp.Data
open System
open System.IO
open System.Runtime.InteropServices
open System.Reflection
open System.Text.Json
open System.Text.Encodings.Web
open System.Text.Unicode

[<Literal>]
let private ES_CONTINUOUS = 0x80000000u

[<Literal>]
let private ES_SYSTEM_REQUIRED = 0x00000001u

[<Literal>]
let private ES_DISPLAY_REQUIRED = 0x00000002u

[<DllImport("kernel32.dll")>]
extern uint32 SetThreadExecutionState(uint32 esFlags)

[<Sealed>]
type DisplayRequest(callback: string -> unit) =
    do
        SetThreadExecutionState(
            ES_CONTINUOUS
            ||| ES_SYSTEM_REQUIRED
            ||| ES_DISPLAY_REQUIRED
        )
        |> fun x -> callback $"DisplayRequest:SetThreadExecutionState {x}"

    interface IDisposable with
        member _.Dispose() =
            SetThreadExecutionState(ES_CONTINUOUS)
            |> fun x -> callback $"DisplayRequest:Dispose {x}"

let minimizeAllWindows () =
    let shellType =
        Type.GetTypeFromProgID "Shell.Application"

    let shell = Activator.CreateInstance shellType

    shellType.InvokeMember("MinimizeAll", BindingFlags.InvokeMethod, null, shell, [||])
    |> ignore

[<DllImport("user32.dll", CharSet = CharSet.Auto)>]
extern int SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni)

let setWallpaper file =
    SystemParametersInfo(20, 0, file, 1 ||| 2)

let makeDir path =
    let p =
        Path.Combine(Environment.CurrentDirectory, path)

    Directory.CreateDirectory(p).FullName

let loadImage (url, storeTo) =
    match (Http.Request url).Body with
    | Binary bytes ->
        let fileName =
            Path.Combine(storeTo, Path.GetFileName url)

        File.WriteAllBytes(fileName, bytes)
        Ok fileName
    | Text text -> Error text

let toJson x =
    let opt =
        JsonSerializerOptions(Encoder = JavaScriptEncoder.Create UnicodeRanges.All)

    System.Text.Json.JsonSerializer.Serialize(x, opt)

let show a = Console.Title <- a

let isNew (src: string, dir) =
    Path.Combine(dir, Path.GetFileName src)
    |> File.Exists
    |> not

let isRollback () =
    Environment.GetCommandLineArgs()
    |> Array.contains "rollback"

let isReqdisplay () =
    Environment.GetCommandLineArgs()
    |> Array.contains "display"

let args () =
    Environment.GetCommandLineArgs() |> Array.tail

type Interval =
    | Zero
    | Minutes of int

/// interval repeat in minutes

let interval def =
    Environment.GetCommandLineArgs()
    |> Array.tryFind (fun x -> x.StartsWith("--interval"))
    |> function
        | Some v ->
            v.Split("=")
            |> fun xs ->
                if xs.Length = 2 then
                    Array.get xs 1 |> int
                else
                    def
        | None -> def

let repeat () =
    Environment.GetCommandLineArgs()
    |> Array.tryFind (fun x -> x.StartsWith("--repeat"))
    |> function
        | Some v ->
            v.Split("=")
            |> fun xs ->
                if xs.Length = 2 then
                    Array.get xs 1 |> int
                else
                    1
        | None -> 1

let beep () = Console.Beep(440, 100)

let sleep minutes =
    async {
        let dueTime = TimeSpan.FromMinutes(int64 minutes)
        do! Async.Sleep dueTime
    }
    |> Async.RunSynchronously
