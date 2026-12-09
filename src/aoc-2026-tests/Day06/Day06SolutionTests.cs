using aoc_2026.Day06;

namespace aoc_2026_tests.Day06
{
    [TestFixture]
    public class Day06SolutionTests
    {
        // 4--9--2
        // |  |  |
        // 1--6--5
        // |  |  |
        // 3--8--7

        // 140--36--169--199--34
        //  |   |    |    |
        // 66 --71--117--50 --37
        //  |   |    |    |
        // 180--188--35 --108-135
        //  |   |    |    |
        // 173--27--29 --95 --125
        //  |   |    |    |
        // 51 --68--111--26 --85


        [TestCase(@"

7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3

", ExpectedResult = 6)]

        [TestCase(@"
140-36,66
36-140,169,71
169-117,199
199-50,34
34-199,37

66-71,180
71-117,36,188
117-50,35
50-37,108
37-135

180-66,188,173
188-35,27
35-108,29
108-135,95
135-37,125

173-27,51
27-29,68
29-95,111
95-125,26
125-85

51-173,68
68-111
111-26
26-85
85-26,125

", ExpectedResult = 35)]
        public int AlgorithmCheck(string puzzleInput)
        {
            // Arrange
            var solution = new Day06Solution();

            // Act
            var result = solution.SolveCenter(puzzleInput);

            // Assert
            return result;
        }
    }
};
