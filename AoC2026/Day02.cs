namespace AoC2026
{
    public class Day02
    {
        private static readonly Dictionary<char, int> WaypointIndex = new()
        {
            {'r', 0},
            {'o', 1},
            {'y', 2},
            {'g', 3},
            {'b', 4},
            {'v', 5}
        };

        private const string ActualInput = @"vobbovyoybbvvryoyovbbrrbvvbbbyvyrboybyoovbybvbbborroovvvbvoyvovoybyybooybyyovvbbyoyroyobryryryyobovbbvyoyyyovorooyorbyobybrovbovoryrybbvvvbrbyoboyrroyybyrbvoorbovvbbryyoobovrobovrbyyyyvbrorryyorroryoyroobrvoyrbrybobbbbrvrrbbvrvvvorrvrovbrrbbrovvyrbovborbrrorybrvrvroyyboobroroorbovrvbrbvvbbooryoyryyvoobrboybvyyrbvyyyobvborvroovyyrybbrrbvobbbbrvrbroybbyyoybvboooobrovrorybovbbyybvvybrrbrbvyrrboboyroyoyybybrbyyrvroyrbrbovbbbbvoyoyrrrybbybbbbybbrrorbobooyoyryybbobobbbbrbbyyvbybrrovybvbrobybbyrvyobyyvrobybroboobrrbyobbvbvbrorvovyobvvovorvbovoroboboyyrobbrvvrbvbovyyoyvboobryyoorboyooybybyoroybobvyorybbrrboboobvobvrrybyvvobrybrrrbbybbyybbvborbbvbbbbvrybbvbrovyvyybroooyoyyrrvoybobybyyobbyvvobobbyyrbbrbvyrbyybboobvrbovyovvboyboyoybboyrvooorboobbboybvyrorryovrbyborrroorrvryyobyyoorvrbyvvyvbovvobvbrryyyybbrbrrybyvrbvrrrryoybrrrbyyvorybrryyobvbbvryryyroyrroooybrybbroovryovbyobybbbbboyrbovyrbrrbryrryrorbbrobbybyobvoybybvbrbyyyyryboobvyyvyy";

        [Theory]
        [InlineData("obbvb", 16)]
        [InlineData("roygbv", 11)]
        [InlineData("vbgyor", 30)]
        [InlineData("vvvvvv", 35)]
        [InlineData(ActualInput, 3368)]
        public void Puzzle1(string input, long expected)
        {
            var currentPosition = 0;

            var program = input.ToCharArray();

            foreach (var instruction in program)
            {
                var index = WaypointIndex[instruction];
                var diff = index - (currentPosition % 6);
                currentPosition += diff > 0 ? diff : 6 + diff;
            }

            Assert.Equal(expected, currentPosition);
        }

        [Theory]
        [InlineData("vrvbvg", 33)]
        [InlineData("groovyyoyo", 55)]
        [InlineData("roygbvroygbvroygbv", 103)]
        [InlineData(ActualInput, 5629)]
        public void Puzzle2(string input, long expected)
        {
            var currentPosition = 0;

            var program = input.ToCharArray();

            var keys = WaypointIndex.Keys.ToList();
            var reverseKeys = keys.Skip(1).Reverse().ToList();

            var grouped = program.GroupBy(x => x).ToDictionary(x => x.Key, y => y.Count());
            List<char> order = [keys[0], .. reverseKeys];
            foreach (var key in order.Where(grouped.ContainsKey))
            {
                var index = WaypointIndex[key];
                var diff = index - (currentPosition % 6);
                currentPosition += ((diff > 0 ? diff : 6 + diff) + (grouped[key] - 1) * 6);
            }


            Assert.Equal(expected, currentPosition);
        }
    }
}
