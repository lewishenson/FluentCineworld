using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace FluentCineworld
{
    public record Cinema
    {
        public static readonly Cinema AberdeenQueensLinks = new("X079Z", "Aberdeen Queens Links");
        public static readonly Cinema AberdeenUnionSquare = new("X0FR5", "Aberdeen Union Square");
        public static readonly Cinema Aldershot = new("X0NJX", "Aldershot");
        public static readonly Cinema Ashford = new("X06WY", "Ashford");
        public static readonly Cinema Barnsley = new("G01HN", "Barnsley");
        public static readonly Cinema Basildon = new("X06UR", "Basildon");
        public static readonly Cinema Belfast = new("X0787", "Belfast");
        public static readonly Cinema BirminghamBroadStreet = new(
            "X079J",
            "Birmingham Broad Street"
        );
        public static readonly Cinema BirminghamNEC = new("X0VHO", "Birmingham NEC");
        public static readonly Cinema BoldonTyneAndWear = new("X079V", "Boldon Tyne and Wear");
        public static readonly Cinema Bolton = new("X079P", "Bolton");
        public static readonly Cinema Bracknell = new("X104V", "Bracknell");
        public static readonly Cinema Bradford = new("X06X2", "Bradford");
        public static readonly Cinema Braintree = new("X06X3", "Braintree");
        public static readonly Cinema Brighton = new("X079B", "Brighton");
        public static readonly Cinema Broughton = new("X0VHP", "Broughton");
        public static readonly Cinema BurtonUponTrent = new("X06X5", "Burton upon Trent");
        public static readonly Cinema BuryStEdmunds = new("X07MH", "Bury St Edmunds");
        public static readonly Cinema Cardiff = new("X078M", "Cardiff");
        public static readonly Cinema Cheltenham = new("X07P5", "Cheltenham");
        public static readonly Cinema Chesterfield = new("X06X8", "Chesterfield");
        public static readonly Cinema Chichester = new("X06X9", "Chichester");
        public static readonly Cinema Crawley = new("X079C", "Crawley");
        public static readonly Cinema DaltonPark = new("X0X9F", "Dalton Park");
        public static readonly Cinema Didcot = new("X083O", "Didcot");
        public static readonly Cinema Dover = new("X10R9", "Dover");
        public static readonly Cinema Dundee = new("X07A0", "Dundee");
        public static readonly Cinema EastbourneCentral = new("X129J", "Eastbourne Central");
        public static readonly Cinema Edinburgh = new("X07A1", "Edinburgh");
        public static readonly Cinema Ely = new("X0Y4C", "Ely");
        public static readonly Cinema Falkirk = new("X06XA", "Falkirk");
        public static readonly Cinema GlasgowSilverburn = new("X0VQ1", "Glasgow Silverburn");
        public static readonly Cinema GloucesterQuays = new("X079M", "Gloucester Quays");
        public static readonly Cinema HarlowHarveyCentre = new("X0X9G", "Harlow Harvey Centre");
        public static readonly Cinema HarlowQueensgate = new("X079N", "Harlow Queensgate");
        public static readonly Cinema Haverhill = new("X08WO", "Haverhill");
        public static readonly Cinema HemelHempstead = new("X06SL", "Hemel Hempstead");
        public static readonly Cinema HighWycombe = new("X08C8", "High Wycombe");
        public static readonly Cinema Hinckley = new("X0WEF", "Hinckley");
        public static readonly Cinema Hull = new("X079W", "Hull");
        public static readonly Cinema Huntingdon = new("X06XC", "Huntingdon");
        public static readonly Cinema Ipswich = new("X078J", "Ipswich");
        public static readonly Cinema IsleOfWight = new("X07AD", "Isle of Wight");
        public static readonly Cinema Jersey = new("X06XU", "Jersey");
        public static readonly Cinema LeedsWhiteRose = new("X106Z", "Leeds - White Rose");
        public static readonly Cinema LiverpoolSpeke = new("X11BH", "Liverpool - Speke");
        public static readonly Cinema Llandudno = new("X06XE", "Llandudno");
        public static readonly Cinema LondonBexleyheath = new("X06X0", "London - Bexleyheath");
        public static readonly Cinema LondonEnfield = new("X078Z", "London - Enfield");
        public static readonly Cinema LondonFeltham = new("X06XB", "London - Feltham");
        public static readonly Cinema LondonHounslow = new("G01A4", "London - Hounslow");
        public static readonly Cinema LondonIlford = new("X06XD", "London - Ilford");
        public static readonly Cinema LondonLeicesterSquare = new(
            "X06V1",
            "London - Leicester Square"
        );
        public static readonly Cinema LondonSouthRuislip = new("X0Y86", "London - South Ruislip");
        public static readonly Cinema LondonTheO2Greenwich = new(
            "X087G",
            "London - The O2 Greenwich"
        );
        public static readonly Cinema LondonWandsworth = new("X076W", "London - Wandsworth");
        public static readonly Cinema LondonWembley = new("X0SRA", "London - Wembley");
        public static readonly Cinema LondonWestIndiaQuay = new(
            "X0795",
            "London - West India Quay"
        );
        public static readonly Cinema LondonWoodGreen = new("X06XS", "London - Wood Green");
        public static readonly Cinema Luton = new("X06XF", "Luton");
        public static readonly Cinema ManchesterAshtonUnderLyne = new(
            "X06WZ",
            "Manchester - Ashton-under-Lyne"
        );
        public static readonly Cinema ManchesterDidsbury = new("X079R", "Manchester - Didsbury");
        public static readonly Cinema MiltonKeynes = new("X06XG", "Milton Keynes");
        public static readonly Cinema NewcastleUponTyne = new("X06TH", "Newcastle upon Tyne");
        public static readonly Cinema NewportWalesSpyttyPark = new(
            "X078T",
            "Newport Wales - Spytty Park"
        );
        public static readonly Cinema Plymouth = new("X12IU", "Plymouth");
        public static readonly Cinema Rochester = new("X079E", "Rochester");
        public static readonly Cinema Rugby = new("X06XI", "Rugby");
        public static readonly Cinema RushdenLakes = new("X125Z", "Rushden Lakes");
        public static readonly Cinema Sheffield = new("X079Y", "Sheffield");
        public static readonly Cinema Shrewsbury = new("X06XK", "Shrewsbury");
        public static readonly Cinema Solihull = new("X06XL", "Solihull");
        public static readonly Cinema StHelens = new("X06XM", "St Helens");
        public static readonly Cinema StNeots = new("X0TVC", "St Neots");
        public static readonly Cinema Stevenage = new("X06XN", "Stevenage");
        public static readonly Cinema StokeOnTrent = new("X0WEG", "Stoke-on-Trent");
        public static readonly Cinema SwindonShawRidge = new("X079H", "Swindon Shaw Ridge");
        public static readonly Cinema Telford = new("X0U5O", "Telford");
        public static readonly Cinema Wakefield = new("X06XP", "Wakefield");
        public static readonly Cinema Warrington = new("X12IV", "Warrington");
        public static readonly Cinema Watford = new("X11DB", "Watford");
        public static readonly Cinema WestonSuperMare = new("X10KQ", "Weston-super-Mare");
        public static readonly Cinema Whiteley = new("X0WEE", "Whiteley");
        public static readonly Cinema Witney = new("X0FR6", "Witney");
        public static readonly Cinema Wolverhampton = new("X06XR", "Wolverhampton");
        public static readonly Cinema Yeovil = new("X06XT", "Yeovil");
        public static readonly Cinema York = new("X12IW", "York");

        private static readonly IDictionary<string, Cinema> AllKeyedById;

        public static IEnumerable<Cinema> All => AllKeyedById.Values;

        static Cinema()
        {
            AllKeyedById = typeof(Cinema)
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(field => field.FieldType == typeof(Cinema))
                .Select(field => (Cinema)field.GetValue(null))
                .ToDictionary(cinema => cinema!.Id, cinema => cinema);
        }

        private Cinema(string id, string displayName)
        {
            Id = id;
            DisplayName = displayName;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public static Cinema GetById(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("Value cannot be null or empty.", nameof(id));
            }

            return AllKeyedById.TryGetValue(id, out var cinema)
                ? cinema
                : throw new ArgumentOutOfRangeException(
                    nameof(id),
                    id,
                    "Cinema not found with specified id"
                );
        }
    }
}
