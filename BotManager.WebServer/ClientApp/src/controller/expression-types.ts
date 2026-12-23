import type { TypeInfoDto } from "../api/dto/type-info-dto.ts";
import type { ExpressionNode } from "./expression-node.ts";
import type { ExpressionDto } from "../api/dto/expression-dto.ts";
import type { TypePropertyInfoDto } from "../api/dto/type-property-info-dto.ts";

/**
 * This object holds a list of all types.
 * It provides methods to find a type by name, expression name or the object itself.
 */
export class ExpressionTypes {
  /**
   * All registered types.
   */
  private readonly types: TypeInfoDto[] = [];

  public constructor(types: TypeInfoDto[]) {
    this.types = types;
  }

  /**
   * Returns the type (if found) by the full type name.
   */
  public getTypeByTypeName(typeName: string): TypeInfoDto | undefined {
    for (let type of this.types) {
      if (type.typeName == typeName) return type;
    }

    return undefined;
  }

  /**
   * Returns the null type.
   */
  public getNullType(): TypeInfoDto | undefined {
    for (let type of this.types) {
      if (type.isNull) return type;
    }

    return undefined;
  }

  /**
   * Returns the type (if found) by the expression name - including the $.
   */
  public getTypeByExpressionName(
    expressionName: string,
  ): TypeInfoDto | undefined {
    for (let type of this.types) {
      if (type.expressionName == expressionName) return type;
    }

    return undefined;
  }

  /**
   * Returns the type of the given value object. The expected target type should be provided as a hint, if multiple
   * types are possible.
   */
  public getTypeByObject(
    object: any,
    targetType?: TypeInfoDto | null,
  ): TypeInfoDto | undefined {
    // Null
    if (object == null) {
      return this.getNullType();
    }

    // String
    if (typeof object === "string" || object instanceof String) {
      if (targetType?.isEnum) {
        return targetType;
      }

      return this.getTypeByTypeName("System.String");
    }

    // Number
    if (typeof object === "number" || object instanceof Number) {
      if (targetType?.isNative) {
        return targetType;
      }

      return this.getTypeByTypeName("System.Int32");
    }

    // Boolean
    if (object === true || object === true) {
      return this.getTypeByTypeName("System.Boolean");
    }

    // Non-expression types
    if (targetType && !this.isExpressionType(targetType)) {
      return targetType;
    }

    // List
    if (Array.isArray(object)) {
      return this.getTypeByExpressionName("$List");
    }

    // Expression
    for (let propertyName in object) {
      if (propertyName.startsWith("$")) {
        return this.getTypeByExpressionName(propertyName);
      }
    }
  }

  /**
   * Returns true if the given target type can be assigned by the given type.
   */
  public isAssignableFrom(targetType: TypeInfoDto, type: TypeInfoDto): boolean {
    // Handles the root property
    const rootProperty = targetType.properties?.find((p) => p.isRootProperty);
    if (rootProperty) {
      const rootPropertyType = this.getTypeByTypeName(rootProperty.typeName);
      if (rootPropertyType) {
        return this.isAssignableFrom(rootPropertyType, type);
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
  public getAssignableTypes(
    targetType: TypeInfoDto,
    includeAbstract = false,
  ): TypeInfoDto[] {
    const list: TypeInfoDto[] = [];
    for (const type of this.types) {
      if (type.isAbstract && !includeAbstract) continue;
      if (!this.isAssignableFrom(targetType, type)) continue;
      list.push(type);
    }
    return list;
  }

  /**
   * Returns all possible types for the given property.
   * @param propertyInfo The property.
   */
  public getAssignableTypesForProperty(
    propertyInfo: TypePropertyInfoDto,
  ): TypeInfoDto[] {
    const propertyType = this.getTypeByTypeName(propertyInfo.typeName);
    if (!propertyType) return [];

    const assignableTypes = this.getAssignableTypes(propertyType);

    if (!propertyInfo.expressionValueTypeName) return assignableTypes;
    if (!this.isExpressionType(propertyType)) return assignableTypes;

    // Only return the expressions with the matching value type
    return assignableTypes.filter(
      (type) =>
        type.expressionValueTypeName === propertyInfo.expressionValueTypeName,
    );
  }

  /**
   * Returns if the given type is an IExpression.
   */
  public isExpressionType(type: TypeInfoDto | null | undefined): boolean {
    if (type?.typeName === "BotManager.Runtime.IExpression") return true;

    return (
      (type?.parentTypeNames?.indexOf("BotManager.Runtime.IExpression") ??
        -1) >= 0
    );
  }

  /**
   * Creates an empty instance from the given type.
   */
  public createInstance(type?: TypeInfoDto): any {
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
    let properties: any = {};
    let instance: any = properties;

    // Add properties
    for (const property of type.properties) {
      const propertyType = this.getTypeByTypeName(property.typeName);
      const value = this.createInstance(propertyType);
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
   * Returns the element type of list or array type.
   */
  public getListElementType(type: TypeInfoDto): TypeInfoDto | undefined {
    // Typed array
    if (type.typeName.endsWith("[]")) {
      const typeName = type.typeName.substring(0, type.typeName.length - 2);
      return this.getTypeByTypeName(typeName);
    }

    // Normal expression list
    return this.getTypeByTypeName("BotManager.Runtime.IExpression");
  }

  /**
   * Gets the property by name.
   */
  public getProperty(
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
  public getPropertyValue(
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
  public getDisplayNameFromType(type?: TypeInfoDto): string {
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
  public getDisplayTextFromValue(
    value: ExpressionDto,
    type?: TypeInfoDto,
  ): string | undefined {
    if (value === null) return "(null)";

    if (!value) return;

    if (type?.displayText) {
      // Format by injecting properties
      if (typeof value === "object") {
        return type.displayText.replaceAll(
          /{[a-zA-Z0-9]+}/gm,
          (propertyName) => {
            // Remove { }
            propertyName = propertyName.substring(1, propertyName.length - 1);

            const property = this.getProperty(type, propertyName);
            if (!property) return propertyName;

            // Resolve the property value and type
            const propertyValue = this.getPropertyValue(value, property);
            const propertyType = this.getTypeByTypeName(property.typeName);
            const propertyValueType = this.getTypeByObject(
              propertyValue,
              propertyType,
            );
            // Recursively resolve the display text from the property value
            return (
              this.getDisplayTextFromValue(propertyValue, propertyValueType) ??
              propertyName
            );
          },
        );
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

  public buildNode(
    value: any,
    targetTypeName?: string,
    parent?: ExpressionNode,
  ): ExpressionNode {
    const targetType = targetTypeName
      ? this.getTypeByTypeName(targetTypeName)
      : undefined;
    const type = this.getTypeByObject(value, targetType) ?? targetType;

    const node: ExpressionNode = {
      name: this.getDisplayNameFromType(type),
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
          const elementType = this.getListElementType(type);
          for (const child of value) {
            node.children.push(
              this.buildNode(child, elementType?.typeName, node),
            );
          }
        }
      } else if (type.isObject) {
        node.children = [];
        if (value) {
          for (const property of type.properties) {
            const propertyType = this.getTypeByTypeName(property.typeName);
            const propertyValue = this.getPropertyValue(value, property);
            const propertyNode = this.buildNode(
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
}
