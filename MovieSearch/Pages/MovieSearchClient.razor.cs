using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MovieSearch.Pages
{
    //Component base classes are simply C# classes from which your components can inherit.
    //Once you have one, you can put as much or as little of your UI code as you want in
    //there and your component will still be able to make use of it.

    //You create this base class by naming it the exact same name as the corresponding
    //razor page and you add .cs to it. It is essentially like code behind from 
    //web forms.

    public class IndexBase:ComponentBase
    {
        protected string SearchTerm { get; set; }

        List<Data.Movie> Movies { get; set; } = new List<Data.Movie>
        {

            new Data.Movie {Title="12 Angry Men",Year="1957",Image="12AngryMen1957.jpg"},
            new Data.Movie {Title="2001 A Space Odyssey",Year="1968",Image="2001ASpaceOdyssey1968.jpg"},
            new Data.Movie {Title="Casablanca",Year="1942",Image="Casablanca1942.jpg"},
            new Data.Movie {Title="China Town",Year="1974",Image="ChinaTown1974.jpg"},
            new Data.Movie {Title="Citizen Kane",Year="1941",Image="CitizenKane1941.jpg"},
            new Data.Movie {Title="ET",Year="1982",Image="ET1982.jpg"},
            new Data.Movie {Title="Forrest Gump",Year="1994",Image="ForrestGump1994.jpg"},
            new Data.Movie {Title="Gone With The Wind",Year="1939",Image="GoneWithTheWind1939.jpg"},
            new Data.Movie {Title="Lawrence Of Arabia",Year="1962",Image="LawrenceOfArabia1962.jpg"},
            new Data.Movie {Title="One Flew Over The Cuckoos Nest",Year="1975",Image="OneFlewOverTheCuckoosNest1975.jpg"},
            new Data.Movie {Title="On The Waterfront",Year="1954",Image="OnTheWaterfront1954.jpg"},
            new Data.Movie {Title="Psycho",Year="1960",Image="Psycho1960.jpg"},
            new Data.Movie {Title="Raging Bull",Year="1980",Image="RagingBull1980.jpg"},
            new Data.Movie {Title="Schindlers List",Year="1993",Image="SchindlersList1993.jpg"},
            new Data.Movie {Title="Star Wars Episode IV",Year="1977",Image="StarWarsEpisodeIV1977.jpg"},
            new Data.Movie {Title="Sunset Blvd",Year="1950",Image="SunsetBlvd1950.jpg"},
            new Data.Movie {Title="The Bridge On The River Kwai",Year="1957",Image="TheBridgeOnTheRiverKwai1957.jpg"},
            new Data.Movie {Title="The GodFather",Year="1972",Image="TheGodFather1972.jpg"},
            new Data.Movie {Title="The GodFather Part 2",Year="1974",Image="TheGodFatherPart21974.jpg"},
            new Data.Movie {Title="The Shawshank Redemption",Year="1994",Image="TheShawshankRedemption1994.jpg"},
            new Data.Movie {Title="The Silence Of Lambs",Year="1991",Image="TheSilenceOfTheLambs1991.jpg"},
            new Data.Movie {Title="The Sound Of Music",Year="1965",Image="TheSoundOfMusic1965.jpg"},
            new Data.Movie {Title="The Wizard Of Oz",Year="1939",Image="TheWizardOfOz1939.jpg"},
            new Data.Movie {Title="Vertigo",Year="1958",Image="Vertigo1958.jpg"},
            new Data.Movie {Title="West Side Story",Year="1961",Image="WestSideStory1961.jpg"}
        };

        //Read only property which returns a filtered list
        //SearchResults will either:
        //return the full list if SearchTerm is null or empty
        //... or return a filtered list where the movie title continas the
        //search term (ignoring case)

        //note use of IEnumerable
        //This allows readonly access to a collection 
        //then a collection that implements IEnumerable can be used with a for-each statement.
        protected IEnumerable<Data.Movie> SearchResults =>
            Movies.Where(p =>
            string.IsNullOrEmpty(SearchTerm)
            || p.Title.ToLower().Contains(SearchTerm.ToLower())            
            );
    }
}
