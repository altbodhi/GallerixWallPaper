module GallerixWallPaper.MainCore

let out = Utils.makeDir "gallerix"

let days =
    Gallerix.getDays () |> Async.RunSynchronously |> List.sortByDescending _.day

let apply (last: Gallerix.PicOfDay, out) =
    Logger.log (Utils.toJson last)
    let url, filename = Gallerix.getImageUrl last |> Async.RunSynchronously
    Logger.log $"download image {{ \"from\" : \"{url}\" }}"
    let result = Utils.loadImage (url, System.IO.Path.Combine(out, filename))

    match result with
    | Ok f ->
        Utils.setWallpaper f |> fun c -> Logger.log (sprintf "%s set with code %d" f c)
        Utils.show last.AsString
    | Error e -> Logger.log e

let rec rollback (xs: Gallerix.PicOfDay list) =
    match xs with
    | h :: t ->
        let src = h.src

        if Utils.isNew (src, out) then
            apply (h, out)
        else
            rollback t
    | [] -> Logger.log ("no image for rollback")

let newApply () =
    match days with
    | last :: _ ->
        if Utils.isNew (last.src, out) then
            apply (last, out)
        else
            Logger.log (last.author + " " + last.title + " already proccessed.")
    | [] -> Logger.log "Day list is empty."

let execute () =
    if Utils.isRollback () then
        Logger.log "apply rollback."
        rollback days
    else
        Logger.log "apply new."
        newApply ()

    Utils.minimizeAllWindows ()
    Utils.beep ()
