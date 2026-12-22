namespace D20Tek.BlazorComponents.UnitTests.ToggleSwitch;

[TestClass]
public sealed class SwitchInputTests : BunitContext
{
    private IRenderedComponent<SwitchInput> RenderSwitch(
        Action<ComponentParameterCollectionBuilder<SwitchInput>>? configure = null) =>
        Render<SwitchInput>(parameters =>
        {
            parameters.Add(p => p.Name, "notify");
            configure?.Invoke(parameters);
        });

    [TestMethod]
    public void Render_Defaults_RendersUncheckedSwitchWithHiddenFalse()
    {
        // arrange - act
        var cut = RenderSwitch();

        // assert
        var wrapper = cut.Find("div");
        Assert.AreEqual("switch-input toggle-md", wrapper.GetAttribute("class"));
        Assert.IsFalse(wrapper.HasAttribute("style"));

        var control = cut.Find("input[type=checkbox]");
        Assert.AreEqual("switch", control.GetAttribute("role"));
        Assert.AreEqual("switch-input__control", control.GetAttribute("class"));
        Assert.AreEqual("notify", control.GetAttribute("name"));
        Assert.AreEqual("true", control.GetAttribute("value"));
        Assert.IsFalse(control.HasAttribute("checked"));
        Assert.IsFalse(control.HasAttribute("disabled"));
        Assert.IsFalse(control.HasAttribute("aria-describedby"));

        var hidden = cut.Find("input[type=hidden]");
        Assert.AreEqual("notify", hidden.GetAttribute("name"));
        Assert.AreEqual("false", hidden.GetAttribute("value"));
        Assert.IsFalse(hidden.HasAttribute("id"));

        Assert.IsEmpty(cut.FindAll("label"));
        Assert.DoesNotContain("blazor:", cut.Markup);
    }

    [TestMethod]
    public void Render_HiddenFalse_FollowsCheckbox()
    {
        // arrange - act
        var cut = RenderSwitch();

        // assert: binding takes the first value, so the checkbox must come before the hidden input.
        var inputs = cut.FindAll("input");
        Assert.HasCount(2, inputs);
        Assert.AreEqual("checkbox", inputs[0].GetAttribute("type"));
        Assert.AreEqual("hidden", inputs[1].GetAttribute("type"));
    }

    [TestMethod]
    public void Render_Checked_RendersCheckedAttribute()
    {
        // arrange - act
        var cut = RenderSwitch(p => p.Add(x => x.Checked, true));

        // assert
        Assert.IsTrue(cut.Find("input[type=checkbox]").HasAttribute("checked"));
    }

    [TestMethod]
    public void Render_WithLabel_LinksLabelToGeneratedInputId()
    {
        // arrange - act
        var cut = RenderSwitch(p => p.Add(x => x.Label, "Email me"));

        // assert
        var id = cut.Find("input[type=checkbox]").GetAttribute("id");
        Assert.IsFalse(string.IsNullOrWhiteSpace(id));
        var label = cut.Find("label.switch-input__label");
        Assert.AreEqual(id, label.GetAttribute("for"));
        Assert.AreEqual("Email me", label.TextContent);
    }

    [TestMethod]
    public void Render_WithId_UsesIdForInputAndLabel()
    {
        // arrange - act
        var cut = RenderSwitch(p => p
            .Add(x => x.Id, "notify-switch")
            .Add(x => x.Label, "Email me"));

        // assert
        Assert.AreEqual("notify-switch", cut.Find("input[type=checkbox]").GetAttribute("id"));
        Assert.AreEqual("notify-switch", cut.Find("label").GetAttribute("for"));
    }

    [TestMethod]
    public void Render_WithCustomValue_UsesValue()
    {
        // arrange - act
        var cut = RenderSwitch(p => p
            .Add(x => x.Value, "yes")
            .Add(x => x.EmitHiddenFalse, false));

        // assert
        Assert.AreEqual("yes", cut.Find("input[type=checkbox]").GetAttribute("value"));
        Assert.IsEmpty(cut.FindAll("input[type=hidden]"));
    }

    [TestMethod]
    public void Render_Disabled_DisablesInputAndOmitsHiddenFalse()
    {
        // arrange - act
        var cut = RenderSwitch(p => p.Add(x => x.Disabled, true));

        // assert
        Assert.IsTrue(cut.Find("input[type=checkbox]").HasAttribute("disabled"));
        Assert.IsEmpty(cut.FindAll("input[type=hidden]"));
    }

    [TestMethod]
    public void Render_WithAriaDescribedBy_AppliesToInput()
    {
        // arrange - act
        var cut = RenderSwitch(p => p.Add(x => x.AriaDescribedBy, "notify-help"));

        // assert
        Assert.AreEqual("notify-help", cut.Find("input[type=checkbox]").GetAttribute("aria-describedby"));
    }

    [TestMethod]
    public void Render_WithToggleColor_SetsOnColorVariable()
    {
        // arrange - act
        var cut = RenderSwitch(p => p.Add(x => x.ToggleColor, "darkgreen"));

        // assert
        Assert.AreEqual("--switch-input-on-color: darkgreen;", cut.Find("div").GetAttribute("style"));
    }

    [TestMethod]
    public void Render_WithAttributesAndSize_AppliesToWrapper()
    {
        // arrange - act
        var cut = RenderSwitch(p => p
            .Add(x => x.Size, Size.Large)
            .AddUnmatched("class", "extra")
            .AddUnmatched("style", "margin: 1px")
            .AddUnmatched("data-test", "switch"));

        // assert
        var wrapper = cut.Find("div");
        Assert.AreEqual("switch-input toggle-lg extra", wrapper.GetAttribute("class"));
        Assert.AreEqual("margin: 1px;", wrapper.GetAttribute("style"));
        Assert.AreEqual("switch", wrapper.GetAttribute("data-test"));
    }

    [TestMethod]
    public void Render_IsVisibleFalse_RendersNothing()
    {
        // arrange - act
        var cut = RenderSwitch(p => p.Add(x => x.IsVisible, false));

        // assert
        cut.MarkupMatches(string.Empty);
    }
}
