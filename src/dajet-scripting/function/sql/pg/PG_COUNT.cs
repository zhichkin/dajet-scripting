using DaJet.Scripting.Model;
using DaJet.TypeSystem;
using System.Text;

namespace DaJet.Scripting
{
    internal sealed class PG_COUNT : Function
    {
        public override DataType GetReturnType(in FunctionExpression node)
        {
            return DataType.Integer(); //TODO: PG_COUNT_BIG -> DataType.Integer(8)
        }
        public override void Transpile(in SqlTranspiler statement, in FunctionExpression node, in StringBuilder script)
        {
            string value = "E'\\\\x01'::bytea";
        }
    }
}

//ВЫБРАТЬ КОЛИЧЕСТВО(РАЗЛИЧНЫЕ СоставнойПлюсСсылка) КАК COUNT ИЗ Справочник.Тестовый
//SELECT
//(COUNT(DISTINCT CASE WHEN T1._Fld9033_TYPE = '\\001'::bytea THEN '\\001'::bytea END)
//+ COUNT(DISTINCT CASE WHEN T1._Fld9033_TYPE = '\\002'::bytea THEN T1._Fld9033_L END)
//+ COUNT(DISTINCT CASE WHEN T1._Fld9033_TYPE = '\\003'::bytea THEN T1._Fld9033_N END)
//+ COUNT(DISTINCT CASE WHEN T1._Fld9033_TYPE = '\\004'::bytea THEN T1._Fld9033_T END)
//+ COUNT(DISTINCT CASE WHEN T1._Fld9033_TYPE = '\\005'::bytea THEN T1._Fld9033_S END)
//+ COUNT(DISTINCT CASE WHEN T1._Fld9033_TYPE = '\\010'::bytea THEN T1._Fld9033_RRRef END))
//FROM _Reference9023 T1