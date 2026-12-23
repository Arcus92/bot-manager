import type { TypeInfoDto } from "../api/dto/type-info-dto.ts";
import type { TypePropertyInfoDto } from "../api/dto/type-property-info-dto.ts";
import type { ExpressionDto } from "../api/dto/expression-dto.ts";

/**
 * Describes the data class for a
 */
export type ExpressionNode = {
  name: string;
  value?: ExpressionDto;
  type?: TypeInfoDto;
  targetType?: TypeInfoDto;
  documentationXml?: string;
  isList: boolean;
  property?: TypePropertyInfoDto;
  children?: ExpressionNode[];
  parent?: ExpressionNode;
};
