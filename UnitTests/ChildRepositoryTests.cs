/*--------------------------------------------------------------
 *				HTBLA-Leonding / Class: 1xHIF
 *--------------------------------------------------------------
 *              Musterlösung
 *--------------------------------------------------------------
 * Description: ChristmasWish UnitTest
 *--------------------------------------------------------------
 */

namespace UnitTests;

using System.Threading.Tasks;

using FluentAssertions;

using Persistence;

using Xunit;

[Collection(nameof(MyRepositoryTests))]
public sealed class ChildRepositoryTests : RepositoryTest
{
    #region crt and overrides

    public ChildRepositoryTests(RepositoryTestFixture testFixture) : base(testFixture)
    {
    }

    #endregion

}