using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace atividade_imc_mstest;

[TestClass]
public class UnitTest1
{
    [TestMethod]
    public void Calcular_IMC_DeveRetornar_31_25_para_80_e_1_60()
    {
        //arrange
      IMC imc = new IMC(80,1.60);
        //ACT
        imc.Calcular_IMC();
        //assert
        Assert.AreEqual(31.25, imc.imc, 0.01);
    }
}