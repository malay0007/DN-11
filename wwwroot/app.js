const api = "/api";
const $ = id => document.getElementById(id);
const esc = value => String(value ?? "").replace(/[&<>"']/g, c => ({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;"}[c]));
function toast(message){const el=$("toast");el.textContent=message;el.classList.add("show");setTimeout(()=>el.classList.remove("show"),2800)}
async function loadDashboard(){
  const r=await fetch(api+"/dashboard");const d=await r.json();
  $("totalCount").textContent=d.total;$("submittedCount").textContent=d.submitted;$("progressCount").textContent=d.inProgress;$("resolvedCount").textContent=d.resolved;
}
async function loadRequests(){
  const q=new URLSearchParams({search:$("searchBox").value,status:$("statusFilter").value,category:$("categoryFilter").value});
  const r=await fetch(api+"/requests?"+q);const rows=await r.json();
  $("requestRows").innerHTML=rows.map(x=>`<tr>
    <td><b class="request-id">#SR-${String(x.id).padStart(4,"0")}</b><small class="subject">${esc(x.subject)}</small></td>
    <td><b>${esc(x.studentName)}</b><small class="subject">${esc(x.enrollmentNo)}</small></td>
    <td><span class="category">${esc(x.category)}</span></td>
    <td>${new Date(x.createdAt).toLocaleDateString("en-IN",{day:"2-digit",month:"short",year:"numeric"})}</td>
    <td><span class="priority ${x.priority.toLowerCase()}">${esc(x.priority)}</span></td>
    <td><span class="status ${x.status.toLowerCase().replace(" ","-")}">${esc(x.status)}</span></td>
    <td><button class="view-btn" onclick="viewRequest(${x.id})">View ↗</button></td></tr>`).join("");
  $("emptyState").hidden=rows.length!==0;
}
async function refresh(){await Promise.all([loadDashboard(),loadRequests()])}
function openModal(category){$("requestModal").classList.add("open");$("requestModal").setAttribute("aria-hidden","false");if(category)$("formCategory").value=category}
function closeModal(){$("requestModal").classList.remove("open");$("requestModal").setAttribute("aria-hidden","true")}
function closeDetail(){$("detailModal").classList.remove("open")}
$("requestForm").addEventListener("submit",async e=>{
  e.preventDefault();const data=Object.fromEntries(new FormData(e.target).entries());
  const r=await fetch(api+"/requests",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(data)});
  if(!r.ok){const err=await r.json();toast(err.message||"Please check the form details.");return}
  e.target.reset();closeModal();toast("Service request submitted successfully.");await refresh();
});
async function viewRequest(id){
  const r=await fetch(`${api}/requests/${id}`);if(!r.ok)return toast("Request not found.");
  const x=await r.json();$("detailTitle").textContent=`Request #SR-${String(x.id).padStart(4,"0")}`;
  $("detailBody").innerHTML=`<div class="detail-grid"><div><small>STUDENT</small><b>${esc(x.studentName)}</b></div><div><small>ENROLLMENT</small><b>${esc(x.enrollmentNo)}</b></div><div><small>CATEGORY</small><b>${esc(x.category)}</b></div><div><small>PRIORITY</small><b>${esc(x.priority)}</b></div><div><small>STATUS</small><b>${esc(x.status)}</b></div><div><small>SUBMITTED</small><b>${new Date(x.createdAt).toLocaleString("en-IN")}</b></div><div class="full"><small>SUBJECT</small><b>${esc(x.subject)}</b></div><div class="full"><small>DESCRIPTION</small><p>${esc(x.description)}</p></div><div class="full"><small>ADMIN REMARK</small><p>${esc(x.adminRemark||"No remarks added yet.")}</p></div></div>
  <div class="admin-edit"><h3>Staff Update (Demo)</h3><div class="form-grid"><label>Status<select id="editStatus"><option ${x.status==="Submitted"?"selected":""}>Submitted</option><option ${x.status==="In Progress"?"selected":""}>In Progress</option><option ${x.status==="Resolved"?"selected":""}>Resolved</option><option ${x.status==="Rejected"?"selected":""}>Rejected</option></select></label><label>Priority<select id="editPriority"><option ${x.priority==="Low"?"selected":""}>Low</option><option ${x.priority==="Medium"?"selected":""}>Medium</option><option ${x.priority==="High"?"selected":""}>High</option></select></label><label class="full">Admin Remark<textarea id="editRemark" rows="2">${esc(x.adminRemark||"")}</textarea></label></div><div class="modal-actions"><button class="danger" onclick="deleteRequest(${x.id})">Delete</button><button class="primary" onclick="updateRequest(${x.id})">Save Update</button></div></div>`;
  $("detailModal").classList.add("open");
}
async function updateRequest(id){
  const body={status:$("editStatus").value,priority:$("editPriority").value,adminRemark:$("editRemark").value};
  const r=await fetch(`${api}/requests/${id}`,{method:"PUT",headers:{"Content-Type":"application/json"},body:JSON.stringify(body)});
  if(r.ok){closeDetail();toast("Request updated.");await refresh()}else toast("Unable to update request.");
}
async function deleteRequest(id){
  if(!confirm("Delete this service request?"))return;
  const r=await fetch(`${api}/requests/${id}`,{method:"DELETE"});
  if(r.ok){closeDetail();toast("Request deleted.");await refresh()}else toast("Unable to delete request.");
}
$("requestModal").addEventListener("click",e=>{if(e.target===$("requestModal"))closeModal()});
$("detailModal").addEventListener("click",e=>{if(e.target===$("detailModal"))closeDetail()});
refresh();
