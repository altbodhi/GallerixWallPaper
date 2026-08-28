open GallerixWallPaper

Logger.init "gallerix.log"

Logger.log ("start with [" + System.String.Join(", ", Utils.args ()) + "]")

let interval = Utils.interval 20
let repeat = Utils.repeat ()

for i = 1 to repeat do
    Logger.log $"run {i} from {repeat} (sleep {interval} min.)..."
    MainCore.execute ()
    Utils.sleep interval
