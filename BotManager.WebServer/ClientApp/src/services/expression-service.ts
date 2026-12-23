import type { TypeInfoDto } from "../api/dto/type-info-dto.ts";
import type { TypePropertyInfoDto } from "../api/dto/type-property-info-dto.ts";
import type { ExpressionDto } from "../api/dto/expression-dto.ts";
import type { ExpressionNode } from "../types/expression-node.ts";

/**
 * Returns the type (if found) by the full type name.
 */
export function getTypeByTypeName(
  types: TypeInfoDto[],
  typeName: string,
): TypeInfoDto | undefined {
  for (const type of types) {
    if (type.typeName == typeName) return type;
  }
}

/**
 * Returns the null type.
 */
export function getNullType(types: TypeInfoDto[]): TypeInfoDto | undefined {
  for (const type of types) {
    if (type.isNull) return type;
  }
}

/**
 * Returns the type (if found) by the expression name - including the $.
 */
export function getTypeByExpressionName(
  types: TypeInfoDto[],
  expressionName: string,
): TypeInfoDto | undefined {
  for (const type of types) {
    if (type.expressionName == expressionName) return type;
  }
}

/**
 * Returns the type of the given value. The expected target type should be provided as a hint, if multiple types are possible.
 */
export function getTypeByValue(
  types: TypeInfoDto[],
  value: ExpressionDto,
  targetType?: TypeInfoDto | null,
): TypeInfoDto | undefined {
  // Null
  if (value == null) {
    return getNullType(types);
  }

  // String
  if (typeof value === "string" || value instanceof String) {
    if (targetType?.isEnum) {
      return targetType;
    }

    return getTypeByTypeName(types, "System.String");
  }

  // Number
  if (typeof value === "number" || value instanceof Number) {
    if (targetType?.isNative) {
      return targetType;
    }

    return getTypeByTypeName(types, "System.Int32");
  }

  // Boolean
  if (value === true || value === true) {
    return getTypeByTypeName(types, "System.Boolean");
  }

  // Non-expression types
  if (targetType && !isExpressionType(targetType)) {
    return targetType;
  }

  // List
  if (Array.isArray(value)) {
    return getTypeByExpressionName(types, "$List");
  }

  // Expression
  for (const propertyName in value) {
    if (propertyName.startsWith("$")) {
      return getTypeByExpressionName(types, propertyName);
    }
  }
}

/**
 * Returns true if the given target type can be assigned by the given type.
 */
export function isAssignableFrom(
  types: TypeInfoDto[],
  targetType: TypeInfoDto,
  type: TypeInfoDto,
): boolean {
  // Handles the root property
  const rootProperty = targetType.properties?.find((p) => p.isRootProperty);
  if (rootProperty) {
    const rootPropertyType = getTypeByTypeName(types, rootProperty.typeName);
    if (rootPropertyType) {
      return isAssignableFrom(types, rootPropertyType, type);
    }
  }

  // Check exact type
  if (targetType.typeName === type.typeName) return true;

  // Check parent types
  for (const parentTypeName of type.parentTypeNames) {
    // TODO: May support multiple levels of inheritance
    if (targetType.typeName === parentTypeName) return true;
  }

  return false;
}

/**
 * Returns a list of types that are assignable by the given target type.
 */
export function getAssignableTypes(
  types: TypeInfoDto[],
  targetType: TypeInfoDto,
  includeAbstract = false,
): TypeInfoDto[] {
  const list: TypeInfoDto[] = [];
  for (const type of types) {
    if (type.isAbstract && !includeAbstract) continue;
    if (!isAssignableFrom(types, targetType, type)) continue;
    list.push(type);
  }
  return list;
}

/**
 * Returns all possible types for the given property.
 */
export function getAssignableTypesForProperty(
  types: TypeInfoDto[],
  propertyInfo: TypePropertyInfoDto,
): TypeInfoDto[] {
  const propertyType = getTypeByTypeName(types, propertyInfo.typeName);
  if (!propertyType) return [];

  const assignableTypes = getAssignableTypes(types, propertyType);

  if (!propertyInfo.expressionValueTypeName) return assignableTypes;
  if (!isExpressionType(propertyType)) return assignableTypes;

  // Only return the expressions with the matching value type
  return assignableTypes.filter(
    (type) =>
      type.expressionValueTypeName === propertyInfo.expressionValueTypeName,
  );
}

/**
 * Returns if the given type is an IExpression.
 */
export function isExpressionType(
  type: TypeInfoDto | null | undefined,
): boolean {
  if (type?.typeName === "BotManager.Runtime.IExpression") return true;

  return (
    (type?.parentTypeNames?.indexOf("BotManager.Runtime.IExpression") ?? -1) >=
    0
  );
}

/**
 * Returns the element type of list or array type.
 */
export function getListElementType(
  types: TypeInfoDto[],
  type: TypeInfoDto,
): TypeInfoDto | undefined {
  // Typed array
  if (type.typeName.endsWith("[]")) {
    const typeName = type.typeName.substring(0, type.typeName.length - 2);
    return getTypeByTypeName(types, typeName);
  }

  // Normal expression list
  return getTypeByTypeName(types, "BotManager.Runtime.IExpression");
}

/**
 * Gets the property by name.
 */
export function getProperty(
  type: TypeInfoDto,
  propertyName: string,
): TypePropertyInfoDto | undefined {
  for (let property of type.properties) {
    if (
      propertyName.localeCompare(property.name, undefined, {
        sensitivity: "accent",
      }) === 0
    ) {
      return property;
    }
  }
}

/**
 * Returns the value for the given property for this object.
 */
export function getPropertyValue(
  value: ExpressionDto,
  property: TypePropertyInfoDto,
): ExpressionDto {
  if (!value || typeof value !== "object") return;

  // The value still points to the root object, but we need to access the property node.
  for (let propertyName in value) {
    if (propertyName.startsWith("$")) {
      value = value[propertyName];
      break;
    }
  }

  // The property is the only property and its values is stored directly into the content.
  if (property.isRootProperty) return value;

  // Gets the property
  for (let propertyName in value) {
    if (
      propertyName.localeCompare(property.name, undefined, {
        sensitivity: "accent",
      }) === 0
    ) {
      return value[propertyName];
    }
  }
}

/**
 * Gets the display name for the given type.
 */
export function getDisplayNameFromType(type?: TypeInfoDto): string {
  if (!type) {
    return "-/-";
  }

  if (type.expressionName) {
    return type.expressionName;
  }

  let name = type.typeName;
  const index = name.lastIndexOf(".");
  if (index) {
    name = name.substring(index + 1);
  }
  return name;
}

/**
 * Gets the display text for the given value.
 */
export function getDisplayTextFromValue(
  types: TypeInfoDto[],
  value: ExpressionDto,
  type?: TypeInfoDto,
): string | undefined {
  if (value === null) return "(null)";

  if (!value) return;

  if (type?.displayText) {
    // Format by injecting properties
    if (typeof value === "object") {
      return type.displayText.replaceAll(/{[a-zA-Z0-9]+}/gm, (propertyName) => {
        // Remove { }
        propertyName = propertyName.substring(1, propertyName.length - 1);

        const property = getProperty(type, propertyName);
        if (!property) return propertyName;

        // Resolve the property value and type
        const propertyValue = getPropertyValue(value, property);
        const propertyType = getTypeByTypeName(types, property.typeName);
        const propertyValueType = getTypeByValue(propertyValue, propertyType);
        // Recursively resolve the display text from the property value
        return (
          getDisplayTextFromValue(types, propertyValue, propertyValueType) ??
          propertyName
        );
      });
    }
    return type.displayText;
  }

  if (typeof value === "string") {
    return `"${value}"`;
  } else if (typeof value === "boolean") {
    return value.toString();
  } else if (typeof value === "number") {
    return value.toString();
  }
}

/**
 * Creates an empty instance from the given type.
 * @param types The available list of types.
 * @param type The type info to create the instance from.
 */
export function createDefaultFromType(
  types: TypeInfoDto[],
  type?: TypeInfoDto,
): any {
  if (!type || type.isAbstract) return null;

  // Handle native types
  switch (type.typeName) {
    case "System.String":
      return "";
    case "System.Int32":
    case "System.UInt32":
    case "System.Int64":
    case "System.UInt64":
      return 0;
    case "System.Boolean":
      return false;
  }

  // Handle enums
  if (type.isEnum && type.values.length > 0) {
    return type.values[0];
  }

  // Handle lists
  if (type.isList) {
    return [];
  }

  // Handle objects
  const properties: any = {};
  let instance: any = properties;

  // Add properties
  for (const property of type.properties) {
    const propertyType = getTypeByTypeName(types, property.typeName);
    const value = createDefaultFromType(types, propertyType);
    if (property.isRootProperty) {
      return value;
    }

    properties[property.name] = value;
  }

  // Expression wrapper
  if (type.expressionName) {
    instance = {};
    instance[type.expressionName] = properties;
  }

  return instance;
}

/**
 * Combines all information of the given type and value.
 * @param types The available list of types.
 * @param value The value of the type.
 * @param targetTypeName The name of the assigned property type - if available.
 * @param parent The parent node info - if available.
 */
export function createNodeInfo(
  types: TypeInfoDto[],
  value: ExpressionDto,
  targetTypeName?: string,
  parent?: ExpressionNode,
): ExpressionNode {
  const targetType = targetTypeName
    ? getTypeByTypeName(types, targetTypeName)
    : undefined;
  const type = getTypeByValue(types, value, targetType) ?? targetType;

  const node: ExpressionNode = {
    name: getDisplayNameFromType(type),
    value: value,
    parent: parent,
    type: type,
    targetType: targetType,
    documentationXml: type?.documentationXml,
    property: undefined,
    isList: false,
  };

  if (type) {
    if (type.isList) {
      node.children = [];
      node.isList = true;
      if (value) {
        const elementType = getListElementType(types, type);
        for (const child of value) {
          node.children.push(
            createNodeInfo(types, child, elementType?.typeName, node),
          );
        }
      }
    } else if (type.isObject) {
      node.children = [];
      if (value) {
        for (const property of type.properties) {
          const propertyType = getTypeByTypeName(types, property.typeName);
          const propertyValue = getPropertyValue(value, property);
          const propertyNode = createNodeInfo(
            types,
            propertyValue,
            propertyType?.typeName,
            node,
          );
          propertyNode.property = property;
          propertyNode.name = property.name;
          propertyNode.documentationXml = property.documentationXml;
          node.children.push(propertyNode);
        }
      }
    }
  }

  return node;
}
