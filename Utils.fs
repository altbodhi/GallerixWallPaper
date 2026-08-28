module GallerixWallPaper.Utils

open FSharp.Data
open System
open System.IO
open System.Runtime.InteropServices
open System.Reflection

let minimizeAllWindows () =
    let shellType = Type.GetTypeFromProgID "Shell.Application"

    let shell = Activator.CreateInstance shellType

    shellType.InvokeMember("MinimizeAll", BindingFlags.InvokeMethod, null, shell, [||])
    |> ignore

[<DllImport("user32.dll", CharSet = CharSet.Auto)>]
extern int SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni)

let setWallpaper file =
    SystemParametersInfo(20, 0, file, 1 ||| 2)

let makeDir path =
    let p = Path.Combine(Environment.CurrentDirectory, path)

    Directory.CreateDirectory(p).FullName

let loadImage (url, storeTo) =
    match (Http.Request url).Body with
    | Binary bytes ->
        let fileName = Path.Combine(storeTo, Path.GetFileName url)

        File.WriteAllBytes(fileName, bytes)
        Ok fileName
    | Text text -> Error text

let toJson x =
    System.Text.Json.JsonSerializer.Serialize x

let isNew (src: string, dir) =
    Path.Combine(dir, Path.GetFileName src) |> File.Exists |> not

let isRollback () =
    Environment.GetCommandLineArgs() |> Array.contains "rollback"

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
        | Some v -> v.Split("=") |> fun xs -> if xs.Length = 2 then Array.get xs 1 |> int else def
        | None -> def

let repeat () =
    Environment.GetCommandLineArgs()
    |> Array.tryFind (fun x -> x.StartsWith("--repeat"))
    |> function
        | Some v -> v.Split("=") |> fun xs -> if xs.Length = 2 then Array.get xs 1 |> int else 1
        | None -> 1

let beep () = Console.Beep(440, 100)

let sleep minutes =
    async {
        let dueTime = TimeSpan.FromMinutes(int64 minutes)
        do! Async.Sleep dueTime
    }
    |> Async.RunSynchronously
