import { defineStore } from "pinia";
import { ref, reactive, computed} from "vue";
import {
  fetchEmployees,
  fetchDepartments,
  saveCustomView,
  loadSavedViews
} from "@/services/employeeService";
import * as XLSX from "xlsx-js-style";

export const useEmployeeStore = defineStore("employee", () => {
  // ----------------------
  // STATE
  // ----------------------
  const employees = ref([]);
  const departments = ref([]);
  const savedViews = ref([]);

  const isLoading = ref(false);

  const showFilters = ref(false);
  const showDeptDropdown = ref(false);
  const showSavedViews = ref(false);
  const showSaveViewPopup = ref(false);

  const showPopup = ref(false);
  const selectedEmployee = ref(null);

  const saveViewName = ref("");

  const searchQuery = ref("");
  let searchTimeout = null;

const filters = reactive({
  department: [],
  name: "",
  salaryRange: {
    min: 0,
    max: 0
  },
  joiningDate: {
    fromDate: null,
    toDate: null
  }
});


 const showAppliedFilters = ref(false);

  const sortBy = ref("");
  const orderBy = ref("asc");

  const pageNumber = ref(1);
  const pageSize = ref(10);
  const totalCount = ref(0);


  // ----------------------
  // HELPERS
  // ----------------------
  const formatDateForApi=(d) =>{
    if (!d) return null;
    return new Date(d + "T00:00:00").toISOString();
  }

  // ----------------------
  // COMPUTED: Applied Filters
  // ----------------------
  const appliedFilterBadges = computed(() => {
    const f = [];
    if (filters.department.length)
      f.push("Department: " + filters.department.join(", "));
    if (filters.name) f.push("Name: " + filters.name);
    if (filters.salaryRange.min) f.push("Min Salary: " + filters.salaryRange.min);
    if (filters.salaryRange.max) f.push("Max Salary: " + filters.salaryRange.max);
    if (filters.joiningDate.fromDate) f.push("From: " + filters.joiningDate.fromDate);
    if (filters.joiningDate.toDate) f.push("To: " + filters.joiningDate.toDate);
    return f;
  });

  // ----------------------
  // BUILD PAYLOAD FOR API
  // ----------------------
  const buildPayload = () => {
    return {
      department: filters.department.length ? filters.department : null,
      name: filters.name ? [filters.name] : null,
      salary:
        filters.salaryRange.min || filters.salaryRange.max
          ? { min:filters.salaryRange.min, max: filters.salaryRange.max}
          : null,
      joiningDate:
        filters.joiningDate.fromDate || filters.joiningDate.toDate
          ? {
              fromDate: formatDateForApi(filters.joiningDate.fromDate),
              toDate: formatDateForApi(filters.joiningDate.toDate)
            }
          : null,

      searchTerm:searchQuery.value?.trim()||null
    };
  };

  // ----------------------
  // API CALLS
  // ----------------------
  const loadDepartments = async () => {
    const res = await fetchDepartments();
    departments.value = res.data ?? res;
  };

  const loadEmployees = async () => {
    isLoading.value = true;
    try {
      const payload = buildPayload();
       console.log("FILTER SENT TO API FULL:", JSON.stringify(payload, null, 2));
      const res = await fetchEmployees(payload, {
        pageNumber: pageNumber.value,
        pageSize: pageSize.value,
        sortBy: sortBy.value,
        orderBy: orderBy.value
      });

      const data = res.data ?? res;
      employees.value = data.items;
      totalCount.value = data.totalCount;
    } 
    catch (err) {
    console.error("Error fetching employees", err);
    }
    finally {
      isLoading.value = false;
    }
  };

  const loadViews = async () => {
    const res = await loadSavedViews();
    savedViews.value = res.data ?? res;
     console.log("LOADED SAVED VIEWS:", savedViews.value);
  };

  // ----------------------
  // FILTER ACTIONS
  // ----------------------
  function applyFilters() {
    showAppliedFilters.value = true;
    pageNumber.value = 1;
    loadEmployees();
    showFilters.value = false;
    showDeptDropdown.value = false;
    
  }

  function clearFilters() {
    filters.department = [];
    filters.name = "";
    filters.salaryRange.min = 0;
    filters.salaryRange.max = 0;
    filters.joiningDate.fromDate = null;
    filters.joiningDate.toDate = null;

    pageNumber.value = 1;
    showAppliedFilters.value = false; // hide badges

    loadEmployees();
  }

  function removeFilter(f) {
    if (f.startsWith("Department:")) filters.department = [];
    if (f.startsWith("Name:")) filters.name = "";
    if (f.startsWith("Min Salary:")) filters.salaryRange.min = 0;
    if (f.startsWith("Max Salary:")) filters.salaryRange.max = 0;
    if (f.startsWith("From:")) filters.joiningDate.fromDate = null;
    if (f.startsWith("To:")) filters.joiningDate.toDate = null;

    loadEmployees();
  }

   const toggleFilters = () => {
    showFilters.value = !showFilters.value;
};

const toggleDeptDropdown = () => {
  showDeptDropdown.value = !showDeptDropdown.value;
};

const toggleSavedViews = () => {
  showSavedViews.value = !showSavedViews.value;
};

   const openSaveViewPopup = () => {
  showSaveViewPopup.value = true;
};

const closeSaveViewPopup = () => {
  showSaveViewPopup.value = false;
};


  // ----------------------
  // SEARCH
  // ----------------------
  function handleSearchInput() {
    clearTimeout(searchTimeout);
    searchTimeout = setTimeout(() => {
      filters.name = searchQuery.value.trim();
      pageNumber.value = 1;
      loadEmployees();
    }, 400);
  }

  // ----------------------
  // SORTING
  // ----------------------
  function handleSort(column) {
    if (sortBy.value === column) {
      orderBy.value = orderBy.value === "asc" ? "desc" : "asc";
    } else {
      sortBy.value = column;
      orderBy.value = "asc";
    }
    loadEmployees();
  }

  // ----------------------
  // PAGINATION
  // ----------------------
  function changePage(newPage) {
    pageNumber.value = newPage;
    loadEmployees();
  }

  function changePageSize() {
    pageNumber.value = 1;
    loadEmployees();
  }

   const totalPages = computed(() =>
  Math.max(1, Math.ceil(totalCount.value / pageSize.value))
);

 const paginationPages = computed(() => {
  const total = totalPages.value;
  const current = pageNumber.value;

  if (total <= 7) {
    return [...Array(total)].map((_, i) => i + 1);
  }

  const pages = [];

  pages.push(1,2); // always show first page

  if (current > 4) {
    pages.push("..."); // left ellipsis
  }

  const start = Math.max(3, current - 1);
  const end = Math.min(total - 2, current + 1);

  for (let i = start; i <= end; i++) {
    pages.push(i);
  }

  if (current < total - 3) {
    pages.push("..."); // right ellipsis
  }

  pages.push(total-1,total); // always show last page

  return pages;
});


  // ----------------------
  // SAVED VIEWS
  // ----------------------
  async function saveView() {
    const payload = {
      userName: "subi1234",
      viewName: saveViewName.value.trim(),
      viewJson: JSON.stringify(buildPayload())
    };

    await saveCustomView(payload);
    await loadViews();
    showSaveViewPopup.value = false;
    saveViewName.value = "";
  }

const applySavedView = async (view) => {
  const json = typeof view.viewJson === "string"
    ? JSON.parse(view.viewJson)
    : view.viewJson;

  console.log("APPLY VIEW JSON:", json);
  console.log(json.department);

  filters.department = Array.isArray(json.department)
    ? [...json.department]
    : [];

  filters.name =
    json.name && Array.isArray(json.name) && json.name.length
      ? json.name[0]
      : "";

  filters.salaryRange.min = json.salary?.min ?? 0;
  filters.salaryRange.max = json.salary?.max ?? 200000;

  filters.joiningDate.fromDate = json.joiningDate?.fromDate
    ? json.joiningDate.fromDate.substring(0, 10)
    : null;

  filters.joiningDate.toDate = json.joiningDate?.toDate
    ? json.joiningDate.toDate.substring(0, 10)
    : null;

  sortBy.value = json.sortBy ?? "";
  orderBy.value = json.orderBy ?? "asc";
   showAppliedFilters.value = true;
  console.log("AFTER VIEW APPLIED:",  JSON.parse(JSON.stringify(filters)));
  showSavedViews.value = !showSavedViews.value;
 

  await loadEmployees();
};

//downloadExcel

async function downloadExcel() {
  // Build same filter payload
  const payload = buildPayload();

  // Request ALL data
  const res = await fetchEmployees(payload, {
    pageNumber: 1,
    pageSize: 100000, // fetch full filtered dataset
    sortBy: sortBy.value,
    orderBy: orderBy.value
  });

  const data = res.data?.items ?? [];

  if (!data.length) {
    alert("No data to download");
    return;
  }

  // Convert to sheet and save
  const worksheet = XLSX.utils.json_to_sheet(data);
  const workbook = XLSX.utils.book_new();
  XLSX.utils.book_append_sheet(workbook, worksheet, "Employees");

  XLSX.writeFile(workbook, "employees.xlsx");
}

const openPopup = (emp) => {
  selectedEmployee.value = emp;
  showPopup.value = true;
};

  return {
    // state
    employees,
    departments,
    savedViews,
    filters,
    sortBy,
    orderBy,
    searchQuery,
    pageNumber,
    pageSize,
    totalCount,
    isLoading,
    saveViewName,
    showPopup,
    selectedEmployee,

    // computed
    appliedFilterBadges,
    paginationPages,
    totalPages,
  

    // actions
    loadDepartments,
    loadEmployees,
    loadViews,
    applyFilters,
    clearFilters,
    removeFilter,
    handleSearchInput,
    handleSort,
    changePage,
    changePageSize,
    saveView,
    applySavedView,

    // UI toggles
    showFilters,
    showDeptDropdown,
    showSavedViews,
    showSaveViewPopup,
    showAppliedFilters,
    // UI toggles
   toggleFilters,
   toggleDeptDropdown,
   toggleSavedViews,
  
  openSaveViewPopup,
  closeSaveViewPopup,

  openPopup,

  //downloadExcel
   downloadExcel
  };
});
