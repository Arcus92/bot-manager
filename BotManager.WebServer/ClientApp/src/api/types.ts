import { apiGet } from "./api.ts";
import type { TypeInfoDto } from "./dto/type-info-dto.ts";

/**
 * Fetches the current type definition from the application
 */
export const getTypeDefinitions = async () => {
  return await apiGet<TypeInfoDto[]>("/types/");
};
