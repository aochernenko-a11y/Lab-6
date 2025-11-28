using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lab_6;

namespace Lab_6_Tests
{
    [TestClass]
    public class GameManagerTests
    {
        private GameManager manager;

        [TestInitialize]
        public void Init()
        {
            manager = new GameManager();
        }

        [TestMethod]
        public void Add_AddsOneGame()
        {
            manager.Add(new BoardGame("Uno"));
            Assert.AreEqual(1, manager.GetAll().Count);
        }

        [TestMethod]
        public void Find_ReturnsCorrectGame()
        {
            var g = new BoardGame("Uno");
            manager.Add(g);

            var found = manager.Find("Uno");

            Assert.IsNotNull(found);
            Assert.AreEqual("Uno", found.Name);
        }

        [TestMethod]
        public void Remove_DeletesGame()
        {
            manager.Add(new BoardGame("Uno"));

            bool removed = manager.Remove("Uno");

            Assert.IsTrue(removed);
            Assert.AreEqual(0, manager.GetAll().Count);
        }
    }
}
