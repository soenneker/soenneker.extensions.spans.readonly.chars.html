using System;
using AwesomeAssertions;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Spans.ReadOnly.Chars.Html.Tests;

public sealed class ReadOnlySpanCharHtmlExtensionTests : UnitTest
{
    [Test]
    public void LooksLikeHtml_FindsValidTagAfterLiteralLessThan()
    {
        "1 < 2, then <strong>yes</strong>".AsSpan().LooksLikeHtml().Should().BeTrue();
    }

    [Test]
    public void ContainsOpenTagChecksBoundariesAfterUnrelatedText()
    {
        string markup = "<div>img" + new string('x', 160) + "</div><image><imgExtra>";
        markup.AsSpan().ContainsOpenTag("img").Should().BeFalse();
        (markup + "<IMG/>").AsSpan().ContainsOpenTag("img").Should().BeTrue();
    }

    [Test]
    [Arguments(1)]
    [Arguments(2)]
    [Arguments(64)]
    [Arguments(65)]
    public void Long_markup_ignores_attributes_closing_tags_and_longer_names(int length)
    {
        string tag = new string('a', length);
        string markup = $"<article data-name='{tag}'>{new string('x', 160)}</{tag}><{tag}Extra>";
        markup.AsSpan().ContainsOpenTag(tag).Should().BeFalse();
        (markup + "<" + tag.ToUpperInvariant() + "/>").AsSpan().ContainsOpenTag(tag).Should().BeTrue();
    }

    [Test]
    public void Leading_markup_requires_a_later_closing_bracket()
    {
        "<a".AsSpan().LooksLikeHtml().Should().BeFalse();
        "<a ".AsSpan().LooksLikeHtml().Should().BeFalse();
        "<!>".AsSpan().LooksLikeHtml().Should().BeTrue();
        ("<b>" + new string('x', 300)).AsSpan().LooksLikeHtml().Should().BeTrue();
    }
}
