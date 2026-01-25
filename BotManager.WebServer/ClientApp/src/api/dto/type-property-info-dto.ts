export interface TypePropertyInfoDto {
  name: string;
  typeName: string;
  expressionValueTypeNames?: string[];
  documentationXml?: string;
  isRootProperty: boolean;
}
