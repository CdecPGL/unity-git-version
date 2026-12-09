/*
The MIT License (MIT)

Copyright (c) 2018-2021 Cdec

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:
The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.
THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
*/

using System;
using System.IO;
using NUnit.Framework;
using PlanetaGameLabo.UnityGitVersion.Editor;

namespace PlanetaGameLabo.UnityGitVersion.Tests
{
    public class GitOperatorTest
    {
        [Test]
        public void HashIncludesLastWriteTimeOfUntrackedJapanesePath()
        {
            var directory = Directory.CreateDirectory("UnityGitVersionTest-" + Guid.NewGuid().ToString("N"));
            var path = Path.Combine(directory.FullName, "紹介 動画.mp4");
            try
            {
                File.WriteAllText(path, "fixture");
                var firstWriteTime = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                File.SetLastWriteTimeUtc(path, firstWriteTime);
                var firstHash = GitOperator.GetHashOfChangesFromLastCommit(shortVersion: false);

                File.SetLastWriteTimeUtc(path, firstWriteTime.AddMinutes(1));
                var secondHash = GitOperator.GetHashOfChangesFromLastCommit(shortVersion: false);

                Assert.That(firstHash, Does.Match("^[0-9a-f]{40}$"));
                Assert.That(secondHash, Does.Match("^[0-9a-f]{40}$").And.Not.EqualTo(firstHash));
            }
            finally
            {
                File.Delete(path);
                directory.Delete();
            }
        }
    }
}
