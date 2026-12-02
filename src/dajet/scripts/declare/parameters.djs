
DECLARE @boolean  boolean = TRUE
DECLARE @integer  integer    = 100
DECLARE @big_int  integer(8) = 333
DECLARE @int32_to_int64 integer(8) = 333
DECLARE @decimal      decimal  = 123.00
DECLARE @int32_to_dec decimal  = 321
DECLARE @int64_to_dec decimal  = 9876543210
DECLARE @datetime     datetime = '2026-08-01 12:34:56'
DECLARE @string       string = 'Это строка'
DECLARE @str_date     string = '2027-01-01 12:34:56'
DECLARE @str_uuid     string = '11111111-2222-3333-4444-555555555555'
DECLARE @str_entity   string = '{111:11111111-2222-3333-4444-555555555555}'
DECLARE @binary       binary = 0xDEADBEEF
DECLARE @uuid         uuid   = '11111111-2222-3333-4444-555555555555'
DECLARE @entity       entity = {111:11111111-2222-3333-4444-555555555555}
DECLARE @array_empty  array  = []
DECLARE @array_string array(string) = ['aaa','bbb','ccc']
--DECLARE @string_to_array array(string)
--DECLARE @array_to_string string

--DECLARE @int64_to_int32 integer = 9876543210 -- error: long -> int

-- TODO: JSON не поддерживает int64
-- DECLARE @str_bin   binary = '0xDEADBEEF'
-- DECLARE @str_int64 integer(8) = '9876543210'

DECLARE @union_default  union
DECLARE @union_boolean  union = TRUE
DECLARE @union_decimal  union = 1.00
DECLARE @union_integer  union = 1
DECLARE @union_datetime union = '2026-08-01 00:00:00'
DECLARE @union_string   union = 'Union string'
DECLARE @union_entity   union = {111:11111111-2222-3333-4444-555555555555}

RETURN 'SUCCESS'