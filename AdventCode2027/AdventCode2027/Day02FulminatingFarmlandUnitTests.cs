using AdventCode2027.Models;

namespace AdventCode2027;

public class Day02FulminatingFarmlandUnitTests
{
    // Davlun_carnegie values
    public string PuzzlePath { get; set; } = "bbgorbobbobvbbrgrvrroovoovvgggooovbogboobvoogroorrvbgborgrorroogboobvoboroovrobbovgbovrborooroboorobgoorrbbvoobboogrrvbrgbvoboogbvbvrboroogovrgggrorgbooogboogrrovooovbbogvorbgobgrvggbogbvorvvgbbboborbbgovroogoogoorgoovgbgbvrorrorbovrogrgvrrooogoooggvoovovborgogroboorbbgggrooroorrorbgobrbrgbbogbrbogrrorgrvrroovvbbobgbogoorggborooooogbgvrbobbooovrgrbvrorgovbovbgbvggrogrrbgovvrgbovorvgbgovoooogrobggbrvgrrgrobgorbrvoogrogooboobrrgobbrbgoorvbrogvbgrbbbbgbobgbbgovbvogorbbboobvvvooobrogvgovvboggrrvborobrbrgrrrrgrrggobgbobbggroorogoobrbbrbobbbbggrgorooggrgroorobbrgvrorbbbbovbrgrbroogoobobbboggvobrrobrovgvrbvgroorgbgogovrorbvvbobbbobvggrrborgbrvovvvgvorbobgboobbbbgoorboggrobrbrggvgrbvbgbvvrggobvoororobgbvrgbgbbooooobbooborrogggorovgbbobgbbvrggovogobboobgrrrbbgborbbrvgrbbvvvbgbrvooooororobobvgrovogvrvogoogbvoobrgrovboobrbgovboboboobgbvvoorbogbggbbvrovrgggovrbovogggovbggboobbbgggrobobgobbvoorborbooogvbvvgbgrogrrrbobggvvgoorrvrooobroboroorobgbogrgorbgvbgogogvboooobrrrrogrggrvrbovobogbvoboogovbbrobobbggv";

    // davidlundkit values
    public string PuzzlePath2 { get; set; } = "yggvgoyggrgovrgvvogyyvvryyggygvgvvogovyovoggrrvvrovgyvyovyooggyvrgvgvrggggvrrvoggvoyogvvgvygyvgvvgyvyrgggrvggovrgvogrvrovgroorgovgggyyvoygrovyroygogogryvvgrvrroyvovyoyvvovyyogyyogvgvogvvgvgyrgvooyryrgovyvygyyrrvvvyoygyoyovyvgoryyrggvyooovgyvyoggvovyyvgororrrygorgyogggvryyryvgoorgvoyryyovgyvygogogvyvrvygrryogryoyggggryrgroorvvgrygovyvyyvgrrygvorgvooygygovrvvyoggvrgryvvvgvvgvgrgrvoygogvvvyvgvrrygvovvyyvgggvvorgoogvgyggyvvrovygyyorgvgvyoyvyvrorgryyvvogygggovggovvvggyoggvvgvgvgvvoovvovryvvvovgovgrvgooyovgoggyogvrgvgrygyyooorgogoovvyovvvoygvygygoygovgoyogvgogygovgvyggvgvgooyrrvgvggrvvgyyyyygrggvovrvgoryooyrggovvgvoogrygygorvrrrgovvyvvvogygyvygrgrgoyrvgvvrygyyogvrrgoyryrvrvyoyggyrgggyvgorvgyoggvoyvrvvorygovvygovvovvogyovvrvyogvyyrogyvvggvvygooyvggvgvvyvgoovvoggvgrvrgoyoyyovyvyoyoyvyggorvogyogyvyyyyyoygvrgggyrvgvgovyrvgogoorovgvvvgvryovgyvyvyoryoyggogorygvyrgooyvvgryyyrvyvvrgvgoorggvvgrvvgovoyvgyogvoggovoovgvgygvrvovyyovogoyvrvvgoyyovgvygvogyvvvgyyvrrrgryoyvogvvgyovovygvgggvyrggrvvvovrrorvvrgovvoorygvvvrggvgrvrgogooryooggogvoyvy";

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void PathLengthTest_OK(string program, int expectedLength)
    {
        var pathFinder = new PathFinder();
        int actual = pathFinder.CalculateTotalLength(program, 'r');
        Assert.Equal(expectedLength, actual);
    }

    [Fact]
    public void Day02Part_1_OK()
    {
        var pathFinder = new PathFinder();
        int actual = pathFinder.CalculateTotalLength(PuzzlePath2, 'r');
        Assert.Equal(3716, actual); // 3665 is the correct answer for PuzzlePath
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void PathExtendedLengthTest_OK(string program, int expectedLength)
    {
        var pathFinder = new PathFinder();
        int actual = pathFinder.CalculateExtendedTotalLength(program, 'r');
        Assert.Equal(expectedLength, actual);
    }


    [Fact]
    public void Day02Part_2_OK()
    {
        var pathFinder = new PathFinder();
        int actual = pathFinder.CalculateExtendedTotalLength(PuzzlePath2, 'r');
        Assert.Equal(6217, actual);  // 6031 is the correct answer for PuzzlePath
    }
}
