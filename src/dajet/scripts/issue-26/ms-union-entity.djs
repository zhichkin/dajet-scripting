
PRIVATE @Таблица array
DECLARE @uuid    uuid   =    'b188019a-2c11-178f-11f1-fb904a332683'
DECLARE @Ссылка  entity = {57:b188019a-2c11-178f-11f1-fb904a332683}

--SET @Ссылка = ENTITY(57, UUIDDB('4a332683-fb90-11f1-9a01-88b1112c8f17'))

USE 'MS_TEST'
  SELECT Тест = 'ms-union-entity.djs'
       , Ссылка, Ссылка1С = UUID1C(Ссылка)
       , СоставнойМногоСсылок
       , Формат1С = UUID1C(СоставнойМногоСсылок)
       , СсылкаЛитерал = {57:b188019a-2c11-178f-11f1-fb904a332683}
    INTO @Таблица
    FROM Справочник.Тестовый
   WHERE СоставнойМногоСсылок = @Ссылка -- @uuid
   --'b188019a-2c11-178f-11f1-fb904a332683'
   --{57:b188019a-2c11-178f-11f1-fb904a332683}
   --@Ссылка --TYPEOF(NULL) --TYPEOF(@Ссылка) --UUIDOF(@Ссылка)
   -- UUIDDB('4a332683-fb90-11f1-9a01-88b1112c8f17')
END

IF NOT ROW_COUNT() = 1 THEN THROW '[NO MATCH] ms-union-entity.djs' END

RETURN @Таблица