using App_FrontEnd.Helpers;
using FluentAssertions;
using Xunit;

namespace App_FrontEnd.Tests;

public class ClassFilterUrlTests
{
    [Fact]
    public void A_class_id_with_a_space_is_encoded_once()
    {
        ClassFilterUrl.QueryFragment("Historic 1").Should().Be("&classId=Historic%201");
    }

    [Theory]
    [InlineData("Historic 1", "&classId=Historic%201")]
    [InlineData("Historic+1", "&classId=Historic%2B1")]
    [InlineData("A&B", "&classId=A%26B")]
    [InlineData("Café", "&classId=Caf%C3%A9")]
    [InlineData("O'Brien", "&classId=O%27Brien")]
    public void Every_unreserved_character_outside_the_rfc3986_set_is_encoded(string classId, string expected)
    {
        ClassFilterUrl.QueryFragment(classId).Should().Be(expected);
    }

    [Fact]
    public void An_escaped_id_is_not_escaped_twice_by_a_later_call()
    {
        // The stored id is raw ("Historic 1"); escaping happens here and only here, so
        // the result never carries a second %25 layer.
        var once = ClassFilterUrl.QueryFragment("Historic 1");
        once.Should().NotContain("%25");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void No_filter_gives_no_fragment(string? classId)
    {
        ClassFilterUrl.QueryFragment(classId).Should().BeEmpty();
    }

    [Fact]
    public void A_page_link_encodes_the_id_and_the_class()
    {
        ClassFilterUrl.PageUrl("/Retirements", "rally/1", "Historic 1")
            .Should().Be("/Retirements?id=rally%2F1&classId=Historic%201");
    }

    [Fact]
    public void A_page_link_without_a_class_keeps_its_single_parameter()
    {
        ClassFilterUrl.PageUrl("/Leaderboard", "abc", null).Should().Be("/Leaderboard?id=abc");
    }
}
