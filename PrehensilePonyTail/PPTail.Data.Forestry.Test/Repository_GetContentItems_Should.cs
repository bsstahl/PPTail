using Moq;
using PPTail.Interfaces;
using Xunit;

namespace PPTail.Data.Forestry.Test
{
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class Repository_GetContentItems_Should
    {
        [Theory]
        [InlineData("Posts")]
        [InlineData("Pages")]
        public void ReportBothFilesWhenContentIdsAreDuplicated(string folder)
        {
            var id = Guid.NewGuid();
            var repository = CreateRepository(
                new ContentItemFileBuilder().UseRandomValues().Id(id).Build(),
                new ContentItemFileBuilder().UseRandomValues().Id(id).IdDelimiter('\'').Build());

            var error = Assert.Throws<InvalidOperationException>(() =>
                folder == "Posts" ? repository.GetAllPosts() : repository.GetAllPages());

            Assert.Contains(id.ToString(), error.Message);
            Assert.Contains("first.md", error.Message);
            Assert.Contains("second.md", error.Message);
        }

        [Fact]
        public void AllowFilesWithoutAnId()
        {
            var repository = CreateRepository(
                new ContentItemFileBuilder().UseRandomValues().RemoveId().Build(),
                new ContentItemFileBuilder().UseRandomValues().RemoveId().Build());

            Assert.Equal(2, repository.GetAllPosts().Count());
        }

        [Fact]
        public void AcceptTheSameIdsWhenReadingTheCollectionAgain()
        {
            var repository = CreateRepository(
                new ContentItemFileBuilder().UseRandomValues().Build(),
                new ContentItemFileBuilder().UseRandomValues().Build());

            var ids = repository.GetAllPosts().Select(post => post.Id).ToArray();
            Assert.Equal(2, ids.Length);
            Assert.Equal(ids, repository.GetAllPosts().Select(post => post.Id));
        }

        private static IContentRepository CreateRepository(string first, string second)
        {
            var files = new FileSystemBuilder()
                .AddContentItemFile("first.md", first)
                .AddContentItemFile("second.md", second)
                .AddRandomCategories();
            var directory = new Mock<IDirectory>();
            directory.Setup(d => d.EnumerateFiles(It.IsAny<string>()))
                .Returns(files.ContentItemFileNames);

            return (null as IContentRepository).Create(files.Build(), directory.Object, "c:\\");
        }
    }
}
