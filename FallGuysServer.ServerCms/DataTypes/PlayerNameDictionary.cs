using Mediatonic.Tools.ParsingUtils;

namespace FallGuysServer.ServerCms.DataTypes;

[CMSGroup("playername_dictionary")]
public class PlayerNameDictionary : CMSDataGroup
{
    [CMSField("language")]
    public string Language { get; private set; }
    
    [CMSField("first_words")]
    public WordCollection[] FirstWords { get; private set; }
    
    [CMSField("second_words")]
    public WordCollection[] SecondWords { get; private set; }
    
    [CMSField("third_words")]
    public WordCollection[] ThirdWords { get; private set; }
    
    [CMSField("id")]
    public string Id { get; private set; }

    public class WordCollection : CMSDataCollection
    {
        [CMSField("word")]
        public string Word { get; set; }
        // this is always Neutral but it has to be here
        [CMSField("gender")]
        public string Gender { get; set; }
    }
}
