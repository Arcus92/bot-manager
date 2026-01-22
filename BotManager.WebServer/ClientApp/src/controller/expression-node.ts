import type { TypeInfoDto } from "../api/dto/type-info-dto.ts";

/**
 * Describes the data class for a
 */
export type ExpressionNode = {
  name: string;
  value?: any;
  type?: TypeInfoDto;
  targetType?: TypeInfoDto;
  documentationXml?: string;
  isProperty: boolean;
  isList: boolean;
  children?: ExpressionNode[];
  parent?: ExpressionNode;
};
