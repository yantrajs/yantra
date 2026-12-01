using Microsoft.VisualStudio.TestTools.UnitTesting;
using YantraJS.Core;

namespace YantraJS.Tests.Core.Object
{
    /// <summary>
    /// Property keys that look like numbers. Only the canonical form of an integer in 0 .. 2^32 - 2 is an
    /// array index; "02", "1e3" or "3.0" are ordinary property names, and integer keys must survive
    /// JSON.parse and JSON.stringify.
    /// </summary>
    [TestClass]
    public class ArrayIndexKeyTests : BaseTest
    {
        private string Eval(string code) => context.Eval(code).ToString();

        [TestMethod]
        public void LeadingZeroKey_IsAPropertyName()
        {
            Assert.AreEqual("x", Eval("var o = JSON.parse('{\"0123\":\"x\"}'); var k = '0123'; o[k]"));
            Assert.AreEqual("[\"0123\"]{\"0123\":1}", Eval("var o = {}; var k = '0123'; o[k] = 1; JSON.stringify(Object.keys(o)) + JSON.stringify(o)"));
            Assert.AreEqual("true", Eval("'02' in JSON.parse('{\"02\":1}')"));
        }

        [TestMethod]
        public void NonCanonicalNumericStrings_AreNotIndexes()
        {
            Assert.AreEqual("[\"1e3\",\"3.0\",\" 7\"]", Eval("var o = {}; var a = '1e3', b = '3.0', c = ' 7'; o[a] = 1; o[b] = 2; o[c] = 3; JSON.stringify(Object.keys(o))"));
        }

        [TestMethod]
        public void IntegerKeyFromJsonParse_IsReadableInEveryForm()
        {
            Assert.AreEqual("5|5|5", Eval("var o = JSON.parse('{\"4400\":5}'); var k = '4400'; [o[k], o['4400'], o[4400]].join('|')"));
            Assert.AreEqual("{}", Eval("var o = JSON.parse('{\"7\":1}'); delete o['7']; JSON.stringify(o)"));
        }

        [TestMethod]
        public void Stringify_WritesIntegerKeys_AscendingThenStrings()
        {
            Assert.AreEqual("{\"3200041\":{\"a\":1}}", Eval("var o = {}; o[3200041] = {a: 1}; JSON.stringify(o)"));
            Assert.AreEqual("{\"4400\":3,\"3200041\":1,\"x\":2}", Eval("var o = {}; o[3200041] = 1; o.x = 2; o['4400'] = 3; JSON.stringify(o)"));
            Assert.AreEqual("{\"2\":3,\"10\":2,\"b\":1,\"02\":4}", Eval("JSON.stringify(JSON.parse('{\"b\":1,\"10\":2,\"2\":3,\"02\":4}'))"));
            Assert.AreEqual("{\"1\":\"X\",\"b\":\"c\"}", Eval("JSON.stringify({'1': 'a', 'b': 'c'}, function (k, v) { return k === '1' ? 'X' : v; })"));
        }

        [TestMethod]
        public void MapByNumericId_SurvivesTheRoundTrip()
        {
            Assert.AreEqual("3200041,3200042|a|b", Eval(
                "var m = {}; m[3200041] = 'a'; m[3200042] = 'b'; var r = JSON.parse(JSON.stringify(m)); [Object.keys(r).join(','), r[3200041], r['3200042']].join('|')"));
        }

        [TestMethod]
        public void Arrays_AreUnchanged()
        {
            Assert.AreEqual("[1,9,3]", Eval("var a = [1, 2, 3]; a['1'] = 9; JSON.stringify(a)"));
            Assert.AreEqual("6", Eval("var a = []; a['5'] = 1; a.length"));
            Assert.AreEqual("2|[1,2]|7", Eval("var a = [1, 2]; var k = '01'; a[k] = 7; [a.length, JSON.stringify(a), a[k]].join('|')"));
        }
    }
}
