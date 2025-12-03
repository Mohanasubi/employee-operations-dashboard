import api from "../utils/request";


// filter: EmployeeFilterRequest (body)
// pageOrder: { pageNumber, pageSize, sortBy?, orderBy? } passed as query params
export function fetchEmployees(filter = {}, pageOrder = {}) {
  return api.post("/Employee/GetEmployees", filter, {
    params: {
      pageNumber: pageOrder.pageNumber ?? pageOrder.PageNumber ?? 1,
      pageSize: pageOrder.pageSize ?? pageOrder.PageSize ?? 10,
      sortBy: pageOrder.sortBy ?? pageOrder.SortBy,
      orderBy: pageOrder.orderBy ?? pageOrder.OrderBy
    }
  });
}

export function fetchDepartments() {
  return api.get("/Employee/GetDepartments");
}

export function saveCustomView(payload){
  return api.post("/CustomView/SaveCustomView",payload);
}
export function loadSavedViews(){
  return api.get("/CustomView/get-custom-views?userName=subi1234");
}
