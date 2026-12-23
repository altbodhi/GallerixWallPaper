module GallerixWallPaper.Gallerix
//#r "nuget: FSharp.Data"
open FSharp.Data

type PicOfDay =
    { day: string
      author: string
      src: string
      pageUrl: string
      title: string }

type PicOfDay with
    member e.AsString = $"{e.day} {e.author}: {e.title}"

let getUrl pod =
    pod.src.Replace("//rs.gallerix.ru/", "//user.gallerix.ru/").Replace("/tpic/", "/pic/")

let fmtDay (s: string) =
    s.Trim().Split('.') |> Array.rev |> String.concat "-"

let parseNode (n: HtmlNode) =
    let day: string =
        n.CssSelect(".card-block.sui")
        |> List.map (fun x -> x.InnerText() |> fmtDay)
        |> List.head

    let author =
        n.CssSelect(".card-block > p.card-text") |> List.head |> _.InnerText().Trim()

    let page =
        n.CssSelect ".card-block > a"
        |> List.map (fun a -> a.AttributeValue "href")
        |> List.head

    let img =
        n.CssSelect(".card-block > a > img")
        |> List.map (fun (x: HtmlNode) -> (x.AttributeValue("src"), x.AttributeValue("alt")))
        |> List.head

    { day = day
      author = author
      src = fst img |> sprintf "https:%s"
      pageUrl = page
      title = snd img }

let getDays () =
    async {

        let! page = HtmlDocument.AsyncLoad "https://in.gallerix.ru/days/"

        let cards = page.CssSelect("div.row > div.card")

        return cards |> List.map parseNode
    }

let getDay (d: System.DateTime) =
    let cards = getDays () |> Async.RunSynchronously
    let dt = d.ToString("yyyy-MM-dd")
    cards |> List.tryFind (fun x -> x.day = dt)

let getImageUrl (pic: PicOfDay) =
    async {
        let scheme = System.Uri(pic.src).GetLeftPart(System.UriPartial.Scheme)
        let pageUrl = scheme + pic.pageUrl.Substring 2
        System.Console.WriteLine pageUrl
        let! page = HtmlDocument.AsyncLoad pageUrl
        let axpic = page.CssSelect "#axpic" |> List.head
        let url = axpic.AttributeValue "href"
        let img = axpic.CssSelect "img" |> List.head |> (fun i -> i.AttributeValue "src")

        return img, System.IO.Path.GetFileName img
    }
