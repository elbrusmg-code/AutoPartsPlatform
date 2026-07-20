import { apiClient, unwrapApiResponse } from "@/lib/api-client"
export type Alias={id:number;code:string;aliasType:string;isActive:boolean}
export type Fitment={id:number;brandId?:number;brandName?:string;carModelId?:number;carModelName?:string;carGenerationId?:number;carGenerationName?:string;bodyCodeId?:number;bodyCode?:string;engineCodeId?:number;engineCode?:string;yearFrom?:number;yearTo?:number;notes?:string;isActive:boolean}
export type Item={id:number;primaryCode:string;partName:string;brandName?:string;categoryId?:number;subCategoryId?:number;sourceType:string;verificationStatus:string;confidenceScore?:number;notes?:string;isActive:boolean;aliases:Alias[];fitments:Fitment[]}
export type Market={id:number;title:string;slug:string;price:number;currencyCode?:string;mainImageUrl?:string;matchType:string;oemCode?:string;alternativeCode?:string;fitments:Fitment[]}
export type Lookup={inputCode:string;normalizedCode:string;disclaimer:string;status:string;catalogMatches:Item[];marketplaceMatches:Market[];compatibleVehicles:Fitment[];alternativeCodes:string[]}
export type ItemPayload={primaryCode:string;partName:string;brandName?:string;categoryId?:number;subCategoryId?:number;sourceType:number;verificationStatus:number;confidenceScore?:number;notes?:string;isActive:boolean}
export type FitmentPayload={brandId?:number;carModelId?:number;carGenerationId?:number;bodyCodeId?:number;engineCodeId?:number;yearFrom?:number;yearTo?:number;notes?:string}
export async function lookupPartCode(code:string){const r=await apiClient.get<Lookup>("/api/part-codes/lookup",{params:{code}});return unwrapApiResponse<Lookup>(r.data)}
export async function listPartCodes(query=""){const r=await apiClient.get<Item[]>("/api/admin/part-codes",{params:{query}});return unwrapApiResponse<Item[]>(r.data)??[]}
export async function createPartCode(p:ItemPayload){const r=await apiClient.post<Item>("/api/admin/part-codes",p);return unwrapApiResponse<Item>(r.data)}
export async function updatePartCode(id:number,p:ItemPayload){const r=await apiClient.put<Item>(`/api/admin/part-codes/${id}`,p);return unwrapApiResponse<Item>(r.data)}
export async function changePartCodeStatus(id:number,verificationStatus:number,isActive:boolean){const r=await apiClient.patch<Item>(`/api/admin/part-codes/${id}/status`,{verificationStatus,isActive});return unwrapApiResponse<Item>(r.data)}
export async function addAlias(id:number,code:string,aliasType:number){await apiClient.post(`/api/admin/part-codes/${id}/aliases`,{code,aliasType})}
export async function deleteAlias(id:number,aliasId:number){await apiClient.delete(`/api/admin/part-codes/${id}/aliases/${aliasId}`)}
export async function addFitment(id:number,p:FitmentPayload){await apiClient.post(`/api/admin/part-codes/${id}/fitments`,p)}
export async function deleteFitment(id:number,fitmentId:number){await apiClient.delete(`/api/admin/part-codes/${id}/fitments/${fitmentId}`)}
