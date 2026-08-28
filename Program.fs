open GallerixWallPaper

Logger.init "gallerix.log"

Logger.log ("start with [" + System.String.Join(", ", Utils.args ()) + "]")

let interval = Utils.interval 20
let repeat = Utils.repeat ()

let displayReq =
    if Utils.isReqdisplay () then
        new Utils.DisplayRequest(Logger.log)
    else
        Unchecked.defaultof<Utils.DisplayRequest>

for i = 1 to repeat do
    Logger.log $"run {i} from {repeat} (sleep {interval} min.)..."
    MainCore.execute ()

    if i < repeat then
        Utils.sleep interval

for i = 1 to 3 do
    Utils.beep ()

