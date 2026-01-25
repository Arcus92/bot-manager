import type { TypePropertyInfoDto } from "./type-property-info-dto";

export interface TypeInfoDto {
  typeName: string;
  expressionName?: string;
  expressionValueTypeNames?: string[];
  documentationXml?: string;
  isObject: boolean;
  isAbstract: boolean;
  isNative: boolean;
  isList: boolean;
  isEnum: boolean;
  isNull: boolean;
  parentTypeNames: string[];
  properties: TypePropertyInfoDto[];
  values: string[];
}
